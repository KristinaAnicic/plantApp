using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PlantApp.Data;
using PlantApp.Domain.Dtos.Authentication;
using System.Net.Http.Json;

namespace PlantAppTests.IntegrationTests;

public abstract class IntegrationTestBase
{
    protected HttpClient Client => IntegrationTestSetup.Client;
    protected ApiFactory Factory => IntegrationTestSetup.Factory;

    [SetUp]
    public async Task ResetDatabase()
    {
        await using var connection = new NpgsqlConnection(IntegrationTestSetup.Container.GetConnectionString());
        await connection.OpenAsync();
        await IntegrationTestSetup.Respawner.ResetAsync(connection);

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await TestDataSeeder.SeedAsync(db);
    }

    protected async Task<string> GetTokenAsync(string email, string password)
    {
        var loginData = new LoginDto
        {
            UsernameOrEmail = email,
            Password = password
        };

        var response = await Client.PostAsJsonAsync("/api/auth/login", loginData);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TokenResponseDto>();

        return result!.AccessToken;
    }

    protected Task<string> GetUserTokenAsync()
    {
        return GetTokenAsync("user2@test.com", "pass1234");
    }

    protected Task<string> GetAdminTokenAsync()
    {
        return GetTokenAsync("admin@test.com", "pass1234");
    }
}
