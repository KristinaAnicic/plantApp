using Moq;
using PlantApp.Domain.Dtos.Planted;
using PlantApp.Domain.Models;
using PlantApp.Domain.Utils.Exceptions;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceUpdateTests : PlantedServiceBaseTests
{
    [Test]
    public async Task UpdateAsync_UpdatesSuccessfully_WhenUserHasAccess()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var place2 = new Place { Id = 2, UserId = 1, Name = "Place 2" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
            PlantStatusId = 1
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 2,
            DatePlanted = null,
            PlantStatusId = 3  // assuming 3 is the id for "Dead" status
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(2)).ReturnsAsync(place2);
        _statusRepoMock.Setup(s => s.IdExistsAsync(3)).ReturnsAsync(true);

        await _service.UpdateAsync(1, updatedPlantedDto);

        Assert.Multiple(() =>
        {
            Assert.That(existingPlanted.Name, Is.EqualTo("Updated Planted"));
            Assert.That(existingPlanted.PlantId, Is.EqualTo(2));
            Assert.That(existingPlanted.DatePlanted, Is.EqualTo(new DateOnly(2023, 1, 1)));
            Assert.That(existingPlanted.PlaceId, Is.EqualTo(2));
            Assert.That(existingPlanted.PlantStatusId, Is.EqualTo(3));
            Assert.That(existingPlanted.DateOfDeath, Is.Not.Null);
            Assert.That(existingPlanted.DateOfDeath, Is.EqualTo(DateOnly.FromDateTime(DateTime.UtcNow)));
        });

        _repositoryMock.Verify(r => r.UpdateAsync(existingPlanted), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_AllowsAdminToUpdateAnotherUsersPlant()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 1
        };

        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(3); // different user
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(1); // admin role
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(1)).ReturnsAsync(true);

        await _service.UpdateAsync(1, updatedPlantedDto);

        Assert.Multiple(() =>
        {
            Assert.That(existingPlanted.Name, Is.EqualTo("Updated Planted"));
            Assert.That(existingPlanted.PlantId, Is.EqualTo(2));
            Assert.That(existingPlanted.DatePlanted, Is.EqualTo(new DateOnly(2023, 1, 1)));
            Assert.That(existingPlanted.PlaceId, Is.EqualTo(1));
        });

        _repositoryMock.Verify(r => r.UpdateAsync(existingPlanted), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_AddsImages_WhenImagesAreProvided()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
            PlantStatusId = 1
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 1,
            DatePlanted = null,
            PlantStatusId = 2,
            Images = new List<string> { "image1.jpg", "image2.jpg" }
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(2)).ReturnsAsync(true);
        _imageServiceMock.Setup(i => i.AddImagesSafeAsync(It.IsAny<Planted>(), It.IsAny<List<string>>()))
            .Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, updatedPlantedDto);

        _repositoryMock.Verify(r => r.UpdateAsync(existingPlanted), Times.Once);
        _imageServiceMock.Verify(r => r.AddImagesSafeAsync(existingPlanted, updatedPlantedDto.Images), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ReturnsErrorResponse_WhenInputDataIsNull()
    {
        var result = await _service.UpdateAsync(1, null);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Error, Is.EqualTo("Planted data is required."));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsDtoIdMismatch()
    {
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 2,
            Name = "Updated Planted",
            PlaceId = 2
        };

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<DtoIdMismatchException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenExistingPlantedIdIsInvalid()
    {
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlaceId = 2
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Planted?)null);

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 2
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<UnauthorizedException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenPlaceIdIsInvalid()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 2
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(2)).ReturnsAsync((Place?)null);

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsUnauthorizedAccess_WhenUserHasNoAccessToUpdatedPlaceId()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var place2 = new Place { Id = 2, UserId = 2, Name = "Place 2" }; // different user
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 2
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(2)).ReturnsAsync(place2);

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<UnauthorizedException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenStatusIdIsInvalid()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var existingPlanted = new Planted
        {
            Id = 1,
            Name = "Old Planted",
            PlantId = 1,
            PlaceId = 1,
            Place = place,
            DatePlanted = new DateOnly(2023, 1, 1),
        };
        var updatedPlantedDto = new UpsertPlantedDto
        {
            Id = 1,
            Name = "Updated Planted",
            PlantId = 2,
            PlaceId = 2,
            PlantStatusId = 99 // invalid status id
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlanted);
        _placeRepoMock.Setup(p => p.GetByIdAsync(2)).ReturnsAsync(place);
        _statusRepoMock.Setup(s => s.IdExistsAsync(99)).ReturnsAsync(false);

        Assert.That(async () => await _service.UpdateAsync(1, updatedPlantedDto),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Planted>()), Times.Never);
    }
}
