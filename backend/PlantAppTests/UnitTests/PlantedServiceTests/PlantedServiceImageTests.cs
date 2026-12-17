using Moq;
using PlantApp.Domain.Interfaces.Repository;
using PlantApp.Domain.Models;
using PlantApp.Domain.Utils.Exceptions;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceImageTests : PlantedServiceBaseTests
{
    [Test]
    public async Task AddImages_AddsImagesSuccessfully_WhenUserHasAccess()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var imagesToAdd = new List<string> { "image1.jpg", "image2.jpg" };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _imageServiceMock.Setup(i => i.AddImagesToEntityAsync(existingPlanted, imagesToAdd))
            .Returns(Task.CompletedTask);

        await _service.AddImages(1, imagesToAdd);
        _imageServiceMock.Verify(i => i.AddImagesToEntityAsync(existingPlanted, imagesToAdd), Times.Once);
    }

    [Test]
    public async Task AddImages_ThrowsNotFoundException_WhenPlantedIdIsInvalid()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Planted?)null);

        Assert.That(async () => await _service.AddImages(1, new List<string> { "image1.jpg" }),
            Throws.TypeOf<NotFoundException>());

        _imageServiceMock.Verify(i => i.AddImagesToEntityAsync(
            It.IsAny<Planted>(), It.IsAny<List<string>>()), Times.Never);
    }

    [Test]
    public async Task AddImages_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        Assert.That(async () => await _service.AddImages(1, new List<string> { "image1.jpg" }),
            Throws.TypeOf<UnauthorizedException>());

        _imageServiceMock.Verify(i => i.AddImagesToEntityAsync(
            It.IsAny<Planted>(), It.IsAny<List<string>>()), Times.Never);
    }

    [Test]
    public async Task AddImages_AllowsAdminToAddImagesToAnotherUsersPlanted()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var imagesToAdd = new List<string> { "image1.jpg", "image2.jpg" };

        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(3); // different user
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(1); // admin role
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _imageServiceMock.Setup(i => i.AddImagesToEntityAsync(existingPlanted, imagesToAdd))
            .Returns(Task.CompletedTask);

        await _service.AddImages(1, imagesToAdd);
        _imageServiceMock.Verify(i => i.AddImagesToEntityAsync(existingPlanted, imagesToAdd), Times.Once);
    }

    [Test]
    public async Task RemoveImageById_RemovesImageSuccessfully_WhenUserHasAccess()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var imageToRemoveId = 10;

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _imageServiceMock.Setup(i => i.RemoveImageFromEntityAsync(existingPlanted, imageToRemoveId, _repositoryMock.Object))
            .Returns(Task.CompletedTask);

        await _service.RemoveImageById(1, imageToRemoveId);

        _imageServiceMock.Verify(i => i.RemoveImageFromEntityAsync(existingPlanted, imageToRemoveId, _repositoryMock.Object), Times.Once);
    }

    [Test]
    public async Task RemoveImageById_ThrowsNotFoundException_WhenPlantedIdIsInvalid()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Planted?)null);

        Assert.That(async () => await _service.RemoveImageById(1, 10),
            Throws.TypeOf<NotFoundException>());

        _imageServiceMock.Verify(i => i.RemoveImageFromEntityAsync(
            It.IsAny<Planted>(), It.IsAny<int>(), It.IsAny<IPlantedRepository>()), Times.Never);
    }

    [Test]
    public async Task RemoveImageById_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var imageToRemoveId = 10;
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        Assert.That(async () => await _service.RemoveImageById(1, imageToRemoveId),
            Throws.TypeOf<UnauthorizedException>());

        _imageServiceMock.Verify(i => i.RemoveImageFromEntityAsync(
            It.IsAny<Planted>(), It.IsAny<int>(), It.IsAny<IPlantedRepository>()), Times.Never);
    }

    [Test]
    public async Task RemoveImageById_AllowsAdminToRemoveImageFromAnotherUsersPlanted()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Planted with Images",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var imageToRemoveId = 10;
        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(3); // different user
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(1); // admin role
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _imageServiceMock.Setup(i => i.RemoveImageFromEntityAsync(existingPlanted, imageToRemoveId, _repositoryMock.Object))
            .Returns(Task.CompletedTask);

        await _service.RemoveImageById(1, imageToRemoveId);
        _imageServiceMock.Verify(i => i.RemoveImageFromEntityAsync(existingPlanted, imageToRemoveId, _repositoryMock.Object), Times.Once);
    }
}
