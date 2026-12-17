using Microsoft.Extensions.Logging;
using Moq;
using PlantApp.Domain.Dtos.Plant;
using PlantApp.Domain.Interfaces;
using PlantApp.Domain.Interfaces.Repository;
using PlantApp.Domain.Models;
using PlantApp.Domain.Models.Categories;
using PlantApp.Domain.Models.Interfaces;
using PlantApp.Domain.Services.Data;
using PlantApp.Domain.Utils.Exceptions;

namespace PlantAppTests.UnitTests;

[TestFixture]
public class PlantServiceTests
{
    private Mock<IPlantRepository> _repositoryMock;
    private Mock<IRepository<Fragrance>> _fragranceRepoMock;
    private Mock<IRepository<HardinessLevel>> _hardinessRepoMock;
    private Mock<IRepository<SpreadType>> _spreadRepoMock;
    private Mock<IRepository<HeightType>> _heightRepoMock;
    private Mock<IRepository<TimeToFullHeight>> _timeToFullHeightRepoMock;
    private Mock<IRepository<PlantFamily>> _plantFamilyRepoMock;
    private Mock<IRepository<SoilType>> _soilRepoMock;
    private Mock<IRepository<Sunlight>> _sunlightRepoMock;
    private Mock<IRepository<Aspect>> _aspectRepoMock;
    private Mock<IRepository<Moisture>> _moistureRepoMock;
    private Mock<IRepository<Ph>> _phRepoMock;
    private Mock<IRepository<Exposure>> _exposureRepoMock;
    private Mock<IRepository<Habit>> _habitRepoMock;
    private Mock<IRepository<Season>> _seasonRepoMock;
    private Mock<IImageService> _imageServiceMock;
    private Mock<ICurrentUserContext> _userContextMock;
    private Mock<ILogger<PlantService>> _loggerMock;
    private PlantService _service;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<IPlantRepository>();
        _fragranceRepoMock = new Mock<IRepository<Fragrance>>();
        _hardinessRepoMock = new Mock<IRepository<HardinessLevel>>();
        _spreadRepoMock = new Mock<IRepository<SpreadType>>();
        _heightRepoMock = new Mock<IRepository<HeightType>>();
        _timeToFullHeightRepoMock = new Mock<IRepository<TimeToFullHeight>>();
        _plantFamilyRepoMock = new Mock<IRepository<PlantFamily>>();
        _soilRepoMock = new Mock<IRepository<SoilType>>();
        _sunlightRepoMock = new Mock<IRepository<Sunlight>>();
        _aspectRepoMock = new Mock<IRepository<Aspect>>();
        _moistureRepoMock = new Mock<IRepository<Moisture>>();
        _phRepoMock = new Mock<IRepository<Ph>>();
        _exposureRepoMock = new Mock<IRepository<Exposure>>();
        _habitRepoMock = new Mock<IRepository<Habit>>();
        _seasonRepoMock = new Mock<IRepository<Season>>();
        _imageServiceMock = new Mock<IImageService>();
        _userContextMock = new Mock<ICurrentUserContext>();
        _loggerMock = new Mock<ILogger<PlantService>>();

        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(1);
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(2); //not admin


        _service = new PlantService(
            _repositoryMock.Object,
            _fragranceRepoMock.Object,
            _hardinessRepoMock.Object,
            _spreadRepoMock.Object,
            _heightRepoMock.Object,
            _timeToFullHeightRepoMock.Object,
            _plantFamilyRepoMock.Object,
            _soilRepoMock.Object,
            _sunlightRepoMock.Object,
            _aspectRepoMock.Object,
            _moistureRepoMock.Object,
            _phRepoMock.Object,
            _exposureRepoMock.Object,
            _habitRepoMock.Object,
            _seasonRepoMock.Object,
            _imageServiceMock.Object,
            _userContextMock.Object,
            _loggerMock.Object
        );
    }

    [Test]
    public async Task GetAllAsync_ReturnsListOfPlants()
    {
        var plants = new List<Plant>
        {
            new Plant { Id = 1, BotanicalName = "Plant 1", CommonName = "Common Plant 1" },
            new Plant { Id = 2, BotanicalName = "Plant 2", CommonName = "Common Plant 2" }
        };
        var total = 25;

        _repositoryMock.Setup(r => r.GetAllPlantsAsync(2)).ReturnsAsync((total, plants));

        var result = await _service.GetAllAsync(2);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Items, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Total, Is.EqualTo(total));
            Assert.That(result.Items.Count, Is.EqualTo(plants.Count));
            Assert.That(result.Items[0].BotanicalName, Is.EqualTo(plants[0].BotanicalName));
            Assert.That(result.Items[0].CommonName, Is.EqualTo(plants[0].CommonName));
            Assert.That(result.Items[1].BotanicalName, Is.EqualTo(plants[1].BotanicalName));
        });
    }

    [Test]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoPlantsExist()
    {
        _repositoryMock.Setup(r => r.GetAllPlantsAsync(1)).ReturnsAsync((0, new List<Plant>()));

        var result = await _service.GetAllAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Items, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(0));
        Assert.That(result.Items, Is.Empty);
    }

    [Test]
    public async Task GetByIdAsync_ReturnsPlant_WhenPlantExists()
    {
        var plant = new Plant { Id = 1, BotanicalName = "Plant 1", CommonName = "Common Plant 1" };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(plant);

        var result = await _service.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.BotanicalName, Is.EqualTo(plant.BotanicalName));
        Assert.That(result.CommonName, Is.EqualTo(plant.CommonName));
    }

    [Test]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenPlantDoesNotExist()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Plant?)null);

        Assert.That(async () => await _service.GetByIdAsync(1), 
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task GetFilteredAsync_ReturnsListOfPlants()
    {
        var filter = new FilterByDto { Name = "Plant", IsLowMaintenance = true };
        var plants = new List<Plant>
        {
            new Plant { Id = 1, BotanicalName = "Plant 1", CommonName = "Common Plant 1", IsLowMaintenance = true },
            new Plant { Id = 2, BotanicalName = "Plant 2", CommonName = "Common Plant 2", IsLowMaintenance = true }
        };

        _repositoryMock.Setup(r => r.GetPlantsFiltered(filter, 2)).ReturnsAsync((25, plants));

        var result = await _service.GetFilteredAsync(filter, 2);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Items, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(25));
        Assert.That(result.Items.Count, Is.EqualTo(plants.Count));
    }

    [Test]
    public async Task GetFilteredAsync_ReturnsEmptyList_WhenNoPlantsMatchFilter()
    {
        var filter = new FilterByDto { Name = "Plant", IsLowMaintenance = true };
        var plants = new List<Plant>();

        _repositoryMock.Setup(r => r.GetPlantsFiltered(filter, 1)).ReturnsAsync((0, plants));

        var result = await _service.GetFilteredAsync(filter, 1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Items, Is.Empty);
        Assert.That(result.Total, Is.EqualTo(0));
    }

    [Test]
    public async Task AddAsync_AddsPlantSuccessfully()
    {
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            SynonymParentPlantId = 10,
            IsLowMaintenance = true,
            FragranceId = 1,
            TimeToFullHeightId = 1,
            SoilTypes = new List<int> { 1, 2 },
            Seasons = new List<int> { 1, 2 },
            Sunlights = new List<int> { 9 }
        };
        Plant? savedPlant = null;

        _repositoryMock.Setup(r => r.IdExistsAsync(10)).ReturnsAsync(true);
        _fragranceRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);
        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);

        _soilRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>())).ReturnsAsync(new List<SoilType> { new SoilType { Id = 1, Name= "Soil 1" }, new SoilType { Id = 2, Name = "Soil 2" } });
        _seasonRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>())).ReturnsAsync(new List<Season> { new Season { Id = 1, Name = "Season 1" }, new Season { Id = 2, Name = "Season 2" } });
        _sunlightRepoMock
            .Setup(r => r.GetByIdsAsync(It.Is<List<int>>(ids => ids.Contains(9))))
            .ReturnsAsync(new List<Sunlight>());

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Plant>()))
            .Callback<Plant>(addedPlant => savedPlant = addedPlant);

        await _service.AddAsync(plant);

        Assert.That(savedPlant, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(savedPlant.BotanicalName, Is.EqualTo("New Plant"));
            Assert.That(savedPlant.CommonName, Is.EqualTo("Common New Plant"));
            Assert.That(savedPlant.SynonymParentPlantId, Is.EqualTo(10));
            Assert.That(savedPlant.IsLowMaintenance, Is.True);

            Assert.That(savedPlant.FragranceId, Is.EqualTo(1));
            Assert.That(savedPlant.TimeToFullHeightId, Is.EqualTo(1));

            Assert.That(savedPlant.SoilTypes.Count, Is.EqualTo(2));
            Assert.That(savedPlant.SoilTypes.First().Name, Is.EqualTo("Soil 1"));
            Assert.That(savedPlant.Seasons.Count, Is.EqualTo(2));
            Assert.That(savedPlant.Seasons.First().Name, Is.EqualTo("Season 1"));
            Assert.That(savedPlant.Sunlights, Is.Empty);
        });
    }

    [Test]
    public async Task AddAsync_SetsSynonymParentPlantIdToNull_WhenParentDoesNotExist()
    {
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            SynonymParentPlantId = 10,
            TimeToFullHeightId = 1,
        };

        _repositoryMock.Setup(r => r.IdExistsAsync(10)).ReturnsAsync(false);
        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);

        await _service.AddAsync(plant);

        _repositoryMock.Verify(r => r.AddAsync(
            It.Is<Plant>(p => p.SynonymParentPlantId == null)), 
            Times.Once);
    }

    [Test]
    public async Task AddAsync_ThrowsNotFoundException_WhenTimeToFullHeightIdDoesNotExist()
    {
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            TimeToFullHeightId = 1,
        };

        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(false);

        Assert.That(async () => await _service.AddAsync(plant), Throws.TypeOf<NotFoundException>());

        _repositoryMock.Verify(r => 
            r.AddAsync(It.IsAny<Plant>()), 
            Times.Never);
    }

    [Test]
    public async Task AddAsync_AddsImages_WhenImagesAreProvided()
    {
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            TimeToFullHeightId = 1,
            Images = new List<string> { "image1.jpg", "image2.jpg" }
        };

        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);
        _imageServiceMock.Setup(i => i.AddImagesSafeAsync(It.IsAny<Plant>(), It.IsAny<List<string>>()))
            .Returns(Task.CompletedTask);

        await _service.AddAsync(plant);

        _imageServiceMock.Verify(i => i.AddImagesSafeAsync(
                It.IsAny<Plant>(),
                It.IsAny<List<string>>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAsync_UpdatesSuccessfully()
    {
        var dto = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 12
        };

        var existingPlant = new Plant
        {
            Id = 1,
            BotanicalName = "Old Plant",
            CommonName = "Old Common Plant",
            IsLowMaintenance = false,
            TimeToFullHeightId = 1,
            SynonymParentPlantId = 10
        };

        var soilTypes = new List<SoilType>{
            new SoilType { Id = 1, Name = "Soil 1" },
            new SoilType { Id = 2, Name = "Soil 2" }
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlant);
        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);
        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(5)).ReturnsAsync(false);
        _repositoryMock.Setup(r => r.IdExistsAsync(10)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.IdExistsAsync(12)).ReturnsAsync(false);
        _soilRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>())).ReturnsAsync(soilTypes);

        var result = await _service.UpdateAsync(1, dto);

        Assert.That(result, Is.Null);
        Assert.That(existingPlant, Is.Not.Null);
        Assert.Multiple(() =>
        {         
            Assert.That(existingPlant.Id, Is.EqualTo(1));
            Assert.That(existingPlant.BotanicalName, Is.EqualTo("Updated Plant"));
            Assert.That(existingPlant.CommonName, Is.EqualTo("Updated Common Plant"));
            Assert.That(existingPlant.TimeToFullHeightId, Is.EqualTo(1));
            Assert.That(existingPlant.SynonymParentPlantId, Is.EqualTo(10));
            Assert.That(existingPlant.IsLowMaintenance, Is.True);
            Assert.That(existingPlant.SoilTypes.Count, Is.EqualTo(2));
            Assert.That(existingPlant.SoilTypes.Any(s => s.Id == 1 && s.Name == "Soil 1"), Is.True);
        });

        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Plant>()), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ThrowsDtoIdMismatch()
    {
        var dto = new UpsertPlantDto
        {
            Id = 2,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            TimeToFullHeightId = 1
        };
        Assert.That(async () => await _service.UpdateAsync(1, dto),
            Throws.TypeOf<DtoIdMismatchException>());
    }

    [Test]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenPlantDoesNotExist()
    {
        var dto = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            TimeToFullHeightId = 1
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Plant?)null);

        Assert.That(async () => await _service.UpdateAsync(1, dto),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task AddAsync_AddsOrReplacesImages_WhenImagesAreProvided()
    {
        var plant = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            TimeToFullHeightId = 1,
            Images = new List<string> { "image1.jpg", "image2.jpg" }
        };

        var existingPlant = new Plant
        {
            Id = 1,
            BotanicalName = "Old Plant",
            CommonName = "Old Common Plant",
            TimeToFullHeightId = 1,
            Images = new List<Image>{new Image { Id = 1, Url = "oldimage.jpg", UserId = 1 }}
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingPlant);
        _timeToFullHeightRepoMock.Setup(r => r.IdExistsAsync(1)).ReturnsAsync(true);
        _imageServiceMock.Setup(i => i.AddImagesSafeAsync(It.IsAny<Plant>(), It.IsAny<List<string>>()))
            .Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, plant);

        _imageServiceMock.Verify(i => i.AddImagesSafeAsync(
                It.Is<Plant>(p => p.Id == 1),
                It.Is<List<string>>(images =>
                images.Contains("image1.jpg") &&
                images.Contains("image2.jpg"))),
            Times.Once);
    }

    [Test]
    public async Task UpdateAync_ReturnsErrorResponse_WhenUpdateDataIsNull()
    {
        var result = await _service.UpdateAsync(1, null);
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Error, Is.EqualTo("Plant data is required."));
    }

    [Test]
    public async Task DeleteAsync_FullyDeletedSuccessfully()
    {
        var plant = new Plant
        {
            Id = 1,
            BotanicalName = "Plant 1",
            CommonName = "Common Plant 1",
            TimeToFullHeightId = 1
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(plant);

        await _service.DeleteAsync(1);
        _repositoryMock.Verify(r => r.DeleteAsync(plant, false), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_SoftDeletedSuccessfully()
    {
        var plant = new Plant
        {
            Id = 1,
            BotanicalName = "Plant 1",
            CommonName = "Common Plant 1",
            TimeToFullHeightId = 1,
            PlantedList = new List<Planted> { new Planted { Id = 1, PlaceId = 10, PlantId = 1, DatePlanted = new DateOnly(2026, 1, 1) } }
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(plant);

        await _service.DeleteAsync(1);

        _repositoryMock.Verify(r => r.DeleteAsync(plant, false), Times.Never);
        _repositoryMock.Verify(r => r.DeleteAsync(plant), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenPlantDoesNotExist()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Plant?)null);

        Assert.That(async () => await _service.DeleteAsync(1),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task AddImages_CallsImageServiceAndRepository()
    {
        List<string> images = new List<string> { "image1.jpg", "image2.jpg" };
        var plant = new Plant
        {
            Id = 1,
            BotanicalName = "Plant 1",
            CommonName = "Common Plant 1",
            TimeToFullHeightId = 1
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(plant);
        _imageServiceMock.Setup(im => im.AddImagesToEntityAsync(It.IsAny<Plant>(), It.IsAny<List<string>>()))
            .Returns(Task.CompletedTask);

        await _service.AddImages(1, images);

        _imageServiceMock.Verify(i => i.AddImagesToEntityAsync(plant, It.IsAny<List<string>>()), Times.Once);
        _repositoryMock.Verify(r => r.UpdateAsync(plant), Times.Once);
    }

    [Test]
    public async Task AddImages_ThrowsNotFoundException_WhenPlantDoesNotExist()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Plant?)null);

        Assert.That(async () => await _service.AddImages(1, new List<string> { "image1.jpg" }),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task RemoveImageById_CallsImageService()
    {
        var plant = new Plant
        {
            Id = 1,
            BotanicalName = "Plant 1",
            CommonName = "Common Plant 1",
            TimeToFullHeightId = 1,
            Images = new List<Image> { new Image { Id = 5, Url = "image5.jpg", UserId = 1 } }
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(plant);
        _imageServiceMock.Setup(im => im.RemoveImageFromEntityAsync(It.IsAny<Plant>(), It.IsAny<int>(), _repositoryMock.Object))
            .Returns(Task.CompletedTask);

        await _service.RemoveImageById(1, 5);
        _imageServiceMock.Verify(i => i.RemoveImageFromEntityAsync(plant, 5, _repositoryMock.Object), Times.Once);
    }

    [Test]
    public async Task RemoveImageById_ThrowsNotFoundException_WhenPlantDoesNotExist()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Plant?)null);

        Assert.That(async () => await _service.RemoveImageById(1, 5),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task GetMultiReferenceDataAsync_ReturnsMappedReferenceData()
    {
        var aspects = new List<Aspect>{
            new Aspect { Id = 1, Name = "Aspect 1" },
            new Aspect { Id = 2, Name = "Aspect 2" }
        };

        var soilTypes = new List<SoilType>{
            new SoilType { Id = 1, Name = "Soil 1" },
            new SoilType { Id = 2, Name = "Soil 2" }
        };

        var seasons = new List<Season>{
            new Season { Id = 1, Name = "Spring" }
        };

        _aspectRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(aspects);
        _soilRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(soilTypes);
        _seasonRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(seasons);
        _sunlightRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Sunlight>());
        _moistureRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Moisture>());
        _phRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Ph>());
        _exposureRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Exposure>());
        _habitRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Habit>());

        var result = await _service.GetMultiReferenceDataAsync();

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Aspects.Count, Is.EqualTo(2));
            Assert.That(result.Aspects.First().Id, Is.EqualTo(1));
            Assert.That(result.Aspects.First().Name, Is.EqualTo("Aspect 1"));

            Assert.That(result.SoilTypes.Count, Is.EqualTo(2));
            Assert.That(result.SoilTypes.First().Name, Is.EqualTo("Soil 1"));

            Assert.That(result.Seasons.Count, Is.EqualTo(1));
            Assert.That(result.Seasons.First().Name, Is.EqualTo("Spring"));
        });
    }

    [Test]
    public async Task GetSinglePlantReferenceDataAsync_ReturnsMappedReferenceData()
    {
        var fragrances = new List<Fragrance>{
            new Fragrance { Id = 1, Name = "Fragrance 1" },
            new Fragrance { Id = 2, Name = "Fragrance 2" }
        };

        var hardinessLevels = new List<HardinessLevel>{
            new HardinessLevel { Id = 1, Level = "Hardiness 1", Description = "Description 1" }
        };

        var timeToFullHeights = new List<TimeToFullHeight>{
            new TimeToFullHeight { Id = 1, Name = "Time 1", MinTime = 1 }
        };

        _fragranceRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(fragrances);
        _hardinessRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(hardinessLevels);
        _timeToFullHeightRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(timeToFullHeights);
        _spreadRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<SpreadType>());
        _heightRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<HeightType>());
        _plantFamilyRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<PlantFamily>());

        var result = await _service.GetSinglePlantReferenceDataAsync();

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Fragrances.Count, Is.EqualTo(2));
            Assert.That(result.Fragrances.First().Name, Is.EqualTo("Fragrance 1"));

            Assert.That(result.HardinessLevels.Count, Is.EqualTo(1));
            Assert.That(result.HardinessLevels.First().Name, Is.EqualTo("Hardiness 1 (Description 1)"));

            Assert.That(result.TimeToFullHeights.Count, Is.EqualTo(1));
            Assert.That(result.TimeToFullHeights.First().Name, Is.EqualTo("Time 1"));
        });
    }

}
