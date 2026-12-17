

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using PlantApp.Domain.Dtos.Authentication;
using PlantApp.Domain.Interfaces.Repository;
using PlantApp.Domain.Models;
using PlantApp.Domain.Services;
using PlantApp.Domain.Utils.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PlantAppTests.UnitTests;

[TestFixture]
public class AuthServiceTests
{
    private Mock<IConfiguration> _configMock;
    private Mock<IUserRepository> _userRepoMock;
    private Mock<IRepository<RefreshToken>> _refreshTokenRepoMock;
    private Mock<ILogger<AuthService>> _loggerMock;
    private AuthService _service;

    [SetUp]
    public void Setup()
    {
        _configMock = new Mock<IConfiguration>();
        _userRepoMock = new Mock<IUserRepository>();
        _refreshTokenRepoMock = new Mock<IRepository<RefreshToken>>();
        _loggerMock = new Mock<ILogger<AuthService>>();
        _configMock.Setup(c => c["Jwt:Key"]).Returns("ThisIsAVeryStrongSecretKeyMadeForTestingAuthorization!12345678901234567890");
        _configMock.Setup(c => c["Jwt:Issuer"]).Returns("IssuerTest");
        _configMock.Setup(c => c["Jwt:Audience"]).Returns("AudienceTest");

        _service = new AuthService(
            _configMock.Object,
            _userRepoMock.Object,
            _refreshTokenRepoMock.Object,
            _loggerMock.Object
        );
    }

    [Test]
    public async Task CreateTokenResponse_ReturnsToken()
    {
        var user = new User
        {
            Id = 1,
            Username = "test",
            DisplayName = "Test User",
            Email = "test@email.com",
            Password = "password",
            RoleId = 2,
            Role = new Role { Name = "user" }
        };

        var result = await _service.CreateTokenResponse(user);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.AccessToken, Is.Not.Empty);
        Assert.That(result.RefreshToken, Is.Not.Empty);
        Assert.That(result.User.Id, Is.EqualTo(user.Id));
    }

    [Test]
    public async Task CreateTokenResponse_ReturnsTokenWithCorrectClaims()
    {
        var user = new User
        {
            Id = 1,
            Username = "test",
            DisplayName = "Test User",
            Email = "test@email.com",
            Password = "password",
            RoleId = 2,
            Role = new Role { Name = "user" }
        };

        var result = await _service.CreateTokenResponse(user);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(result.AccessToken);

        Assert.Multiple(() =>
        {
            Assert.That(token.Issuer, Is.EqualTo("IssuerTest"));
            Assert.That(token.Audiences, Does.Contain("AudienceTest"));
            Assert.That(token.Claims.Any(c => c.Type == ClaimTypes.Name && c.Value == "test"), Is.True);
            Assert.That(token.Claims.Any(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "1"), Is.True);
            Assert.That(token.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "user"), Is.True);
            Assert.That(token.Claims.Any(c => c.Type == "roleId" && c.Value == "2"), Is.True);
        });
    }

    [Test]
    public async Task CreateTokenResponse_SavesRefreshToken()
    {
        var user = new User
        {
            Id = 1,
            Username = "test",
            DisplayName = "Test User",
            Email = "test@email.com",
            Password = "password",
            RoleId = 2,
            Role = new Role { Name = "user" }
        };
        RefreshToken? savedToken = null;
        _refreshTokenRepoMock
            .Setup(rt => rt.AddAsync(It.IsAny<RefreshToken>()))
            .Callback<RefreshToken>(token => savedToken = token);

        var result = await _service.CreateTokenResponse(user);

        var expectedHash = HashToken(result.RefreshToken);

        Assert.That(savedToken, Is.Not.Null);
        Assert.That(savedToken.UserId, Is.EqualTo(user.Id));
        Assert.That(savedToken.Token, Is.EqualTo(expectedHash));
        Assert.That(savedToken.ExpiryTime, Is.InRange(DateTime.UtcNow.AddDays(7).AddSeconds(-5), DateTime.UtcNow.AddDays(7).AddSeconds(5)));
    }

    [Test]
    public async Task RefreshTokens_ReturnsNewTokens_WhenValidRefreshToken()
    {
        var token = "validRefreshToken";
        var hashToken = HashToken(token);
        var existingToken = new RefreshToken
        {
            Token = hashToken,
            UserId = 1,
            ExpiryTime = DateTime.UtcNow.AddDays(1),
        };

        _refreshTokenRepoMock
            .Setup(r => r.GetByKeyAsync(It.IsAny<Expression<Func<RefreshToken, bool>>>()))
            .ReturnsAsync(existingToken);

        _userRepoMock.Setup(u => u.GetByIdAsync(1))
            .ReturnsAsync(new User {
                Id = 1,
                DisplayName = "Test User",
                Username = "test",
                Email = "test@email.com",
                Password = "password",
                RoleId = 2,
                Role = new Role { Name = "user" }
            });

        var result = await _service.RefreshTokens(token);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.AccessToken, Is.Not.Empty);
            Assert.That(result.RefreshToken, Is.Not.EqualTo(token));
            Assert.That(result.User.Id, Is.EqualTo(1));
            Assert.That(existingToken.Token, Is.EqualTo(hashToken));
            Assert.That(existingToken.RevokedAt, Is.Not.Null);
        });

        _refreshTokenRepoMock.Verify(
            r => r.AddAsync(It.IsAny<RefreshToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task RefreshTokens_ThrowsInvalidOperationAppException_WhenInvalidRefreshToken()
    {
        var token = "invalidRefreshToken";

        _refreshTokenRepoMock
            .Setup(r => r.GetByKeyAsync(It.IsAny<Expression<Func<RefreshToken, bool>>>()))
            .ReturnsAsync((RefreshToken?)null);

        var ex = Assert.ThrowsAsync<InvalidOperationAppException>(
            async () => await _service.RefreshTokens(token)
        );

        Assert.That(ex.UserMessage, Is.EqualTo("Refresh token is invalid or expired."));

        _refreshTokenRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<RefreshToken>()),
            Times.Never
        );
    }

    [Test]
    public async Task RefreshTokens_ThrowsNotFoundException_WhenInvalidUserId()
    {
        var token = "validRefreshToken";
        var hashToken = HashToken(token);

        _refreshTokenRepoMock
            .Setup(r => r.GetByKeyAsync(It.IsAny<Expression<Func<RefreshToken, bool>>>()))
            .ReturnsAsync(new RefreshToken
            {
                Token = hashToken,
                UserId = 5,
                ExpiryTime = DateTime.UtcNow.AddDays(1),
            });

        _userRepoMock.Setup(u => u.GetByIdAsync(5))
            .ReturnsAsync((User?)null);

        var ex = Assert.ThrowsAsync<NotFoundException>(
            async () => await _service.RefreshTokens(token)
        );

        Assert.That(ex.UserMessage, Is.EqualTo("User not found"));

        _refreshTokenRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<RefreshToken>()),
            Times.Never
        );

        _refreshTokenRepoMock.Verify(
            r => r.AddAsync(It.IsAny<RefreshToken>()),
            Times.Never
        );
    }

    [Test]
    public async Task LoginUser_ReturnsToken_WhenValidLogin()
    {
        var credentials = new LoginDto
        {
            UsernameOrEmail = "user",
            Password = "password"
        };

        _userRepoMock.Setup(u => u.GetByKeyAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>()))
            .ReturnsAsync(new User
            {
                Id = 1,
                Username = "user",
                DisplayName = "Test User",
                Email = "user@example.com",
                Password = BCrypt.Net.BCrypt.EnhancedHashPassword("password"),
                RoleId = 2,
                Role = new Role { Name = "user" }      
            });

        var result = await _service.LoginUser(credentials);

        Assert.That(result.Item1, Is.Not.Null);
        Assert.That(result.Item2, Is.Null);
        Assert.That(result.Item1.AccessToken, Is.Not.Empty);
        Assert.That(result.Item1.RefreshToken, Is.Not.Empty);
        Assert.That(result.Item1.User.Id, Is.EqualTo(1));

        _refreshTokenRepoMock.Verify(
            r => r.AddAsync(It.IsAny<RefreshToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task LoginUser_ReturnsErrorResponse_WhenInvalidLogin()
    {
        var credentials = new LoginDto
        {
            UsernameOrEmail = "user",
            Password = "wrongPassword"
        };

        _userRepoMock.Setup(u => u.GetByKeyAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>()))
            .ReturnsAsync(new User
            {
                Id = 1,
                Username = "user",
                DisplayName = "Test User",
                Email = "user@example.com",
                Password = BCrypt.Net.BCrypt.EnhancedHashPassword("password"),
                RoleId = 2,
                Role = new Role { Name = "user" }
            });

        var result = await _service.LoginUser(credentials);

        Assert.That(result.Item1, Is.Null);
        Assert.That(result.Item2, Is.Not.Null);
        Assert.That(result.Item2.StatusCode, Is.EqualTo(StatusCodes.Status401Unauthorized));
        Assert.That(result.Item2.Error, Is.EqualTo("Username or password is incorrect."));

        _refreshTokenRepoMock.Verify(
            r => r.AddAsync(It.IsAny<RefreshToken>()),
            Times.Never
        );
    }


    [Test]
    public async Task LoginUser_ReturnsErrorResponse_WhenInvalidUsernameOrEmail()
    {
        var credentials = new LoginDto
        {
            UsernameOrEmail = "nonExistingUser",
            Password = "wrongPassword"
        };

        _userRepoMock.Setup(u => u.GetByKeyAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>()))
            .ReturnsAsync((User?)null);

        var result = await _service.LoginUser(credentials);

        Assert.That(result.Item1, Is.Null);
        Assert.That(result.Item2, Is.Not.Null);
        Assert.That(result.Item2.StatusCode, Is.EqualTo(StatusCodes.Status401Unauthorized));
        Assert.That(result.Item2.Error, Is.EqualTo("Username or password is incorrect."));

        _refreshTokenRepoMock.Verify(
            r => r.AddAsync(It.IsAny<RefreshToken>()),
            Times.Never
        );
    }

    [Test]
    public async Task Logout_RevokesRefreshToken_WhenValidToken()
    {
        var token = "validRefreshToken";
        var hashToken = HashToken(token);
        _refreshTokenRepoMock
            .Setup(r => r.GetByKeyAsync(It.IsAny<Expression<Func<RefreshToken, bool>>>()))
            .ReturnsAsync(new RefreshToken { 
                Token = hashToken,
                UserId = 1,
                ExpiryTime = DateTime.UtcNow.AddDays(1),
            });

        await _service.Logout(token);

        _refreshTokenRepoMock.Verify(r => r.UpdateAsync(
            It.Is<RefreshToken>(t =>
                t.Token == hashToken &&
                t.UserId == 1 &&
                t.RevokedAt != null)),
            Times.Once);
    }

    [Test]
    public async Task Logout_DoesNotUpdate_WhenInvalidToken()
    {
        var token = "invalidRefreshToken";

        _refreshTokenRepoMock
            .Setup(r => r.GetByKeyAsync(It.IsAny<Expression<Func<RefreshToken, bool>>>()))
            .ReturnsAsync((RefreshToken?)null);

        await _service.Logout(token);

        _refreshTokenRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<RefreshToken>()),
            Times.Never);
    }

    private static string HashToken(string token)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
