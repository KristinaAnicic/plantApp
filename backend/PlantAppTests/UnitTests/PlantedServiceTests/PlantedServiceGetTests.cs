using Moq;
using PlantApp.Domain.Models;
using PlantApp.Domain.Utils.Exceptions;
using System.Linq.Expressions;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceGetTests : PlantedServiceBaseTests
{
    [Test]
    public async Task GetAllByUserIdAsync_ReturnsMappedPlantedWithNumberOfDeadPlants_WhenUserHasAccess()
    {
        var plantedList = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 2 }
        };
        _repositoryMock.Setup(r => r.GetPlantedPlantsByUserId(1)).ReturnsAsync(plantedList);
        _repositoryMock.Setup(r => r.GetNumOfDeadPlants(1)).ReturnsAsync(5);

        var result = await _service.GetAllByUserIdAsync(null);

        Assert.That(result.Planted.Count, Is.EqualTo(2));
        Assert.That(result.Planted[0].Id, Is.EqualTo(1));
        Assert.That(result.Planted[1].Id, Is.EqualTo(2));
        Assert.That(result.NumOfDeadPlants, Is.EqualTo(5));
    }

    [Test]
    public async Task GetAllByUserIdAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var plantedList = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 2 }
        };
        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(2); // different user
        _repositoryMock.Setup(r => r.GetPlantedPlantsByUserId(1)).ReturnsAsync(plantedList);
        _repositoryMock.Setup(r => r.GetNumOfDeadPlants(1)).ReturnsAsync(5);

        Assert.That(async () => await _service.GetAllByUserIdAsync(1),
            Throws.TypeOf<UnauthorizedException>());
    }

    [Test]
    public async Task GetAllByUserIdGroupedByPlaceAsync_ReturnesGroupedPlants_WhenUserHasAccess()
    {
        var plantedList = new Dictionary<Place, List<Planted>>
        {
            {
                new Place { Id = 1, UserId = 1, Name = "Place 1" }, new List<Planted>
                {
                    new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
                    new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 1 }
                }
            },
            {
                new Place { Id = 2, UserId = 1, Name = "Place 2" }, new List<Planted>
                {
                    new Planted { Id = 3, PlantId = 3, DatePlanted = new DateOnly(2023, 3, 1), PlaceId = 2 }
                }
            }
        };

        _repositoryMock.Setup(r => r.GetPlantedPlantsByUserIdGrouped(1)).ReturnsAsync(plantedList);

        var result = await _service.GetAllByUserIdGroupedByPlaceAsync(null);

        Assert.That(result.Count, Is.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Place, Is.Not.Null);
            Assert.That(result[0].Place.Id, Is.EqualTo(1));
            Assert.That(result[0].Place.Name, Is.EqualTo("Place 1"));
            Assert.That(result[0].Planted, Is.Not.Null);
            Assert.That(result[0].Planted.Count, Is.EqualTo(2));

            Assert.That(result[1].Place, Is.Not.Null);
            Assert.That(result[1].Place.Id, Is.EqualTo(2));
            Assert.That(result[1].Place.Name, Is.EqualTo("Place 2"));
            Assert.That(result[1].Planted, Is.Not.Null);
            Assert.That(result[1].Planted.Count, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task GetAllByUserIdGroupedByPlaceAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var plantedList = new Dictionary<Place, List<Planted>>
        {
            {
                new Place { Id = 1, UserId = 1, Name = "Place 1" }, new List<Planted>
                {
                    new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
                    new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 1 }
                }
            }
        };
        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(2); // different user
        _repositoryMock.Setup(r => r.GetPlantedPlantsByUserIdGrouped(1)).ReturnsAsync(plantedList);

        Assert.That(async () => await _service.GetAllByUserIdGroupedByPlaceAsync(1),
            Throws.TypeOf<UnauthorizedException>());
    }

    [Test]
    public async Task GetAllDeadPlantsAsync_ReturnsDeadPlants_WhenUserHasAccess()
    {
        var deadPlants = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 2 }
        };
        _repositoryMock.Setup(r => r.GetAllDeadPlantsAsync(1)).ReturnsAsync(deadPlants);

        var result = await _service.GetAllDeadPlantsAsync(null);

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Id, Is.EqualTo(1));
        Assert.That(result[1].Id, Is.EqualTo(2));
    }

    [Test]
    public async Task GetAllDeadPlantsAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var deadPlants = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 2 }
        };
        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(2); // different user
        _repositoryMock.Setup(r => r.GetAllDeadPlantsAsync(1)).ReturnsAsync(deadPlants);

        Assert.That(async () => await _service.GetAllDeadPlantsAsync(1),
            Throws.TypeOf<UnauthorizedException>());
    }

    [Test]
    public async Task GetAllByPlaceIdAsync_ReturnsPlanted_WhenUserHasAccess()
    {
        var plantedList = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 1 }
        };
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(new Place { Id = 1, UserId = 1, Name = "Place 1" });
        _repositoryMock.Setup(r => r.GetPlantedPlantsByPlaceId(1)).ReturnsAsync(plantedList);

        var result = await _service.GetAllByPlaceIdAsync(1);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("Place 1"));
            Assert.That(result.Planted, Is.Not.Null);
            Assert.That(result.Planted.Count, Is.EqualTo(2));
            Assert.That(result.Planted[0].Id, Is.EqualTo(1));
            Assert.That(result.Planted[1].Id, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task GetAllByPlaceId_ThrowsNotFoundException_WhenPlaceIsInvalid()
    {
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync((Place?)null);

        Assert.That(async () => await _service.GetAllByPlaceIdAsync(1),
            Throws.TypeOf<NotFoundException>());
        _repositoryMock.Verify(r => r.GetPlantedPlantsByPlaceId(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task GetAllByPlaceIdAsync_ThrowsUnauthorizedException_WhenUserHasNoAccess()
    {
        var plantedList = new List<Planted>
        {
            new Planted { Id = 1, PlantId = 1, DatePlanted = new DateOnly(2023, 1, 1), PlaceId = 1 },
            new Planted { Id = 2, PlantId = 2, DatePlanted = new DateOnly(2023, 2, 1), PlaceId = 1 }
        };

        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(2); // different user
        _placeRepoMock.Setup(p => p.GetByIdAsync(1)).ReturnsAsync(new Place { Id = 1, UserId = 1, Name = "Place 1" });
        _repositoryMock.Setup(r => r.GetPlantedPlantsByPlaceId(1)).ReturnsAsync(plantedList);

        Assert.That(async () => await _service.GetAllByPlaceIdAsync(1),
            Throws.TypeOf<UnauthorizedException>());
    }

    [Test]
    public async Task GetByIdAsync_ReturnsPlanted_WhenUserHasAccess()
    {
        var place = new Place { Id = 1, UserId = 1, Name = "Place 1" };
        var reminders = new List<Reminder>
        {
            new Reminder { Id = 1, PlantedId = 1, NextDueDate = new DateTime(2027, 1, 15), FrequencyNum = 1, FrequencyTypeId = 1 },  //should be second
            new Reminder { Id = 2, PlantedId = 1, NextDueDate = new DateTime(2027, 1, 10), FrequencyNum = 2, FrequencyTypeId = 2 } //should be first
        };

        var logs = new List<GrowthLog>
        {
            new GrowthLog { Id = 1, Title = "Growth Log 1", ObservationDate = new DateOnly(2026, 10, 1), CreatedAt = new DateTime(2026, 10, 1) },  //should be last
            new GrowthLog { Id = 2, Title = "Growth Log 2", ObservationDate = new DateOnly(2026, 11, 15), CreatedAt = new DateTime(2026, 11, 15) },  //should be second
            new GrowthLog { Id = 3, Title = "Growth Log 3", ObservationDate = new DateOnly(2026, 11, 15), CreatedAt = new DateTime(2026, 11, 20) } //should be first
        };

        var planted = new Planted
        {
            Id = 1,
            Name = "Planted 1",
            PlantId = 1,
            DatePlanted = new DateOnly(2023, 1, 1),
            PlaceId = 1,
            Place = place,
            Reminders = reminders,
            CreatedAt = new DateTime(2023, 1, 1)
        };

        _repositoryMock.Setup(r => r.GetPlantedById(1)).ReturnsAsync(planted);
        _growthLogRepoMock.Setup(r => r.GetAllGrowthLogsByPlantedId(1, null)).ReturnsAsync(logs);

        var result = await _service.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("Planted 1"));

            Assert.That(result.Place, Is.Not.Null);
            Assert.That(result.Place.Id, Is.EqualTo(1));

            Assert.That(result.NextReminders, Is.Not.Null);
            Assert.That(result.NextReminders.Count, Is.EqualTo(2));
            Assert.That(result.NextReminders[0].Id, Is.EqualTo(2));
            Assert.That(result.NextReminders[1].Id, Is.EqualTo(1));

            Assert.That(result.GrowthLogs, Is.Not.Null);
            Assert.That(result.GrowthLogs.Count, Is.EqualTo(3));
            Assert.That(result.GrowthLogs[0].Id, Is.EqualTo(3));
            Assert.That(result.GrowthLogs[1].Id, Is.EqualTo(2));
            Assert.That(result.GrowthLogs[2].Id, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenPlantedIsInvalid()
    {
        _repositoryMock.Setup(r => r.GetPlantedById(1)).ReturnsAsync((Planted?)null);

        Assert.That(async () => await _service.GetByIdAsync(1),
            Throws.TypeOf<NotFoundException>());
        _growthLogRepoMock.Verify(r => r.GetAllGrowthLogsByPlantedId(It.IsAny<int>(), null), Times.Never);
    }

    [Test]
    public async Task GetByIdAsync_ThrowsUnauthorizedAccess_WhenUserHasNoAccess()
    {
        var place = new Place { Id = 1, UserId = 2, Name = "Place 1" }; // different user
        var planted = new Planted { Id = 1, Name = "Planted 1", PlantId = 1, PlaceId = 1, Place = place, DatePlanted = new DateOnly(2023, 1, 1) };

        _repositoryMock.Setup(r => r.GetPlantedById(1)).ReturnsAsync(planted);

        Assert.That(async () => await _service.GetByIdAsync(1),
            Throws.TypeOf<UnauthorizedException>());
        _growthLogRepoMock.Verify(r => r.GetAllGrowthLogsByPlantedId(It.IsAny<int>(), null), Times.Never);
    }

    [Test]
    public async Task GetReferences_ReturnsSuccessfully()
    {
        var places = new List<Place>
        {
            new Place { Id = 1, UserId = 1, Name = "Place 1" },
            new Place { Id = 2, UserId = 1, Name = "Place 2" }
        };
        var status = new List<PlantStatus>
        {
            new PlantStatus { Id = 1, Name = "Status 1" },
            new PlantStatus { Id = 2, Name = "Status 2" }
        };
        var groups = new List<PlantGroup>
        {
            new PlantGroup { Id = 1, Name = "Group 1" }
        };
        _placeRepoMock.Setup(r => r.GetAllByKeyAsync(
            It.IsAny<Expression<Func<Place, bool>>>())).ReturnsAsync(places);
        _statusRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(status);
        _groupRepoMock.Setup(r => r.GetAllByKeyAsync(
            It.IsAny<Expression<Func<PlantGroup, bool>>>())).ReturnsAsync(groups);

        var result = await _service.GetReferences();

        Assert.That(result.Places, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Places.Count, Is.EqualTo(2));
            Assert.That(result.Places.First().Name, Is.EqualTo("Place 1"));
            Assert.That(result.PlantGroups, Is.Not.Null);
            Assert.That(result.PlantGroups.Count, Is.EqualTo(1));
            Assert.That(result.PlantGroups.First().Name, Is.EqualTo("Group 1"));
            Assert.That(result.PlantStatuses, Is.Not.Null);
            Assert.That(result.PlantStatuses.Count, Is.EqualTo(2));
            Assert.That(result.PlantStatuses.First().Name, Is.EqualTo("Status 1"));
        });

        _placeRepoMock.Verify(r => r.GetAllByKeyAsync(
            It.Is<Expression<Func<Place, bool>>>(predicate =>
                predicate.Compile()(new Place { Name = "Place 1", UserId = 1 }))),
            Times.Once);
    }
}
