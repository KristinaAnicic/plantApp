using Moq;
using PlantApp.Domain.Dtos.Planted;
using PlantApp.Domain.Models;
using PlantApp.Domain.Utils.Exceptions;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceAddTests : PlantedServiceBaseTests
{
    [Test]
    public async Task AddAsync_AddsPlanted_WhenUserHasAccess()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 1
        };
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        Planted? addedPlanted = null;

        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(1)).ReturnsAsync(true);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Planted>()))
            .Callback<Planted>(p => addedPlanted = p);

        await _service.AddAsync(newPlanted);

        Assert.That(addedPlanted, Is.Not.Null);
        Assert.That(addedPlanted.Name, Is.EqualTo("New Planted"));
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Once);
    }

    [Test]
    public async Task AddAsync_AddsImages_WhenImagesAreProvided()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = new DateOnly(2023, 1, 1),
            PlantStatusId = 1,
            Images = new List<string> { "image1.jpg", "image2.jpg" }
        };
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        Planted? addedPlanted = null;

        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(1)).ReturnsAsync(true);
        _imageServiceMock.Setup(i => i.AddImagesSafeAsync(It.IsAny<Planted>(), It.IsAny<List<string>>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Planted>()))
            .Callback<Planted>(p => addedPlanted = p);

        await _service.AddAsync(newPlanted);

        Assert.That(addedPlanted, Is.Not.Null);
        Assert.That(addedPlanted.Name, Is.EqualTo("New Planted"));
        _repositoryMock.Verify(r => r.AddAsync(
            It.IsAny<Planted>()),
            Times.Once);

        _imageServiceMock.Verify(r => r.AddImagesSafeAsync(
            It.IsAny<Planted>(), It.IsAny<List<string>>()),
            Times.Once);
    }

    [Test]
    public async Task AddAsync_ThrowsNotFoundException_WhenPlaceIsInvalid()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 1
        };
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync((Place?)null);

        Assert.That(async () => await _service.AddAsync(newPlanted),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task AddAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 1
        };
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);

        Assert.That(async () => await _service.AddAsync(newPlanted),
            Throws.TypeOf<UnauthorizedException>());
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task AddAsync_ThrowsNotFoundException_WhenStatusIsInvalid()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 1
        };
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(1)).ReturnsAsync(false);

        Assert.That(async () => await _service.AddAsync(newPlanted),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task AddAsync_SetDateOfDeath_WhenStatusIsDead()
    {
        var newPlanted = new UpsertPlantedDto
        {
            Name = "New Planted",
            PlantId = 1,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 3 // assuming 3 is the id for "Dead" status
        };
        Planted? addedPlanted = null;

        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(3)).ReturnsAsync(true);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Planted>()))
            .Callback<Planted>(p => addedPlanted = p);

        await _service.AddAsync(newPlanted);

        Assert.That(addedPlanted, Is.Not.Null);
        Assert.That(addedPlanted.DateOfDeath, Is.Not.Null);
        Assert.That(addedPlanted.DateOfDeath, Is.EqualTo(DateOnly.FromDateTime(DateTime.UtcNow)));
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Once);
    }

    [Test]
    public async Task AddAsync_ReturnsErrorResponse_WhenInputDataIsNull()
    {
        var result = await _service.AddAsync(null);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Error, Is.EqualTo("Planted data is required."));
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Planted>()), Times.Never);
    }
}
