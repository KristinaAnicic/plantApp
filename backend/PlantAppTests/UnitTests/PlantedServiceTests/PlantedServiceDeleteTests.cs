using Moq;
using PlantApp.Domain.Models;
using PlantApp.Domain.Utils.Exceptions;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceDeleteTests : PlantedServiceBaseTests
{
    [Test]
    public async Task DeleteAsync_DeletesSuccessfully_WhenUserHasAccess()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted to Delete",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        await _service.DeleteAsync(1);
        _repositoryMock.Verify(r => r.DeletePlantedAsync(existingPlanted), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenPlantedIdIsInvalid()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Planted?)null);

        Assert.That(async () => await _service.DeleteAsync(1),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.DeletePlantedAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task DeleteAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted to Delete",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        Assert.That(async () => await _service.DeleteAsync(1),
            Throws.TypeOf<UnauthorizedException>());
        _repositoryMock.Verify(r => r.DeletePlantedAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task DeleteAsync_AllowsAdminToDeleteAnotherUsersPlant()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted to Delete",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(3); // different user
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(1); // admin role
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        await _service.DeleteAsync(1);
        _repositoryMock.Verify(r => r.DeletePlantedAsync(existingPlanted), Times.Once);
    }
}
