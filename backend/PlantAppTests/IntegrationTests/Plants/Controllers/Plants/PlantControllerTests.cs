using PlantApp.Domain.Dtos;
using PlantApp.Domain.Dtos.Plant;
using PlantApp.Domain.Models;
using System.Net;
using System.Net.Http.Json;

namespace PlantAppTests.IntegrationTests.Plants.Controllers.Plants;

public class PlantControllerTests : IntegrationTestBase
{
    [Test]
    public async Task GetAll_ReturnsPlantsSuccessfully()
    {
        // Act
        var response = await Client.GetAsync("/api/plant?page=1");
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null); 
        Assert.That(result.Total, Is.EqualTo(6));
        Assert.That(result.Items, Has.Count.EqualTo(6));
        Assert.That(result.Items.First().BotanicalName, Is.EqualTo("Monstera deliciosa"));
    }

    [Test]
    public async Task GetFiltered_FiltersByName_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { Name = "monstera" };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(2));
        Assert.That(result.Items, Has.Count.EqualTo(2));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Monstera deliciosa",
            "Monstera deliciosa var. borsigiana"
        }));
    }

    [Test]
    public async Task GetFiltered_FiltersByLowMaintenanceAndDrought_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { 
            IsLowMaintenance = true,
            IsDroughtResistant = true
        };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(3));
        Assert.That(result.Items, Has.Count.EqualTo(3));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Epipremnum aureum",
            "Lavandula angustifolia",
            "Echinopsis oxygona"
        }));
    }

    [Test]
    public async Task GetFiltered_FiltersByHabit_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { Habits = new List<int> { 12 } };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(2));
        Assert.That(result.Items, Has.Count.EqualTo(2));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Lavandula angustifolia",
            "Echinopsis oxygona",
        }));
    }

    [Test]
    public async Task GetFiltered_FiltersBySoilType_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { SoilType = new List<int> { 1, 2 }, Spread = 4 };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(3));
        Assert.That(result.Items, Has.Count.EqualTo(3));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Monstera deliciosa",
            "Rosa canina",
            "Epipremnum aureum"
        }));
    }

    [Test]
    public async Task GetFiltered_FiltersBySeasonsAndExposure_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { Seasons = new List<int> { 3, 4 }, Exposure = 2 };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(2));
        Assert.That(result.Items, Has.Count.EqualTo(2));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Rosa canina",
            "Lavandula angustifolia"
        }));
    }

    [Test]
    public async Task GetFiltered_FiltersByHeightAndTime_ReturnsPlantsSuccessfully()
    {
        // Arrange
        var filter = new FilterByDto { Height = 3, TimeToFullHeight = 3 };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(2));
        Assert.That(result.Items, Has.Count.EqualTo(2));
        var plantNames = result.Items.Select(p => p.BotanicalName).ToList();
        Assert.That(plantNames, Is.EquivalentTo(new[]
        {
            "Monstera deliciosa",
            "Lavandula angustifolia"
        }));
    }

    [Test]
    public async Task GetFiltered_ReturnsEmptyWhenNoPlantsMatch()
    {
        // Arrange
        var filter = new FilterByDto { 
            Name = "non existant plant",
            IsLowMaintenance = true,
            SoilType = new List<int> { 7 } 
        };
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(0));
        Assert.That(result.Items, Has.Count.EqualTo(0));
    }

    [Test]
    public async Task GetFiltered_ReturnsAll_WhenFilterIsEmpty()
    {
        // Arrange
        var filter = new FilterByDto();
        var json = JsonContent.Create(filter);

        // Act
        var response = await Client.PostAsync("/api/plant/search?page=1", json);
        var result = await response.Content.ReadFromJsonAsync<ListResponse<Plant>>();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Total, Is.EqualTo(6));
        Assert.That(result.Items, Has.Count.EqualTo(6));
    }

    [Test]
    public async Task GetById_ReturnsPlantSuccessfully()
    {
        var response = await Client.GetAsync("/api/plant/1");
        var result = await response.Content.ReadFromJsonAsync<PlantGetDto>();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.PlantId, Is.EqualTo(1));
            Assert.That(result.BotanicalName, Is.EqualTo("Monstera deliciosa"));
            Assert.That(result.Fragrance?.Name, Is.EqualTo("Sweet"));
            Assert.That(result.Family?.Name, Is.EqualTo("Araceae"));
            var habits = result.Habits?.Select(p => p.Name).ToList();
            Assert.That(habits, Is.EquivalentTo(new[]
            {
                "Bushy",
                "Climbing"
            }));
        });
    }

    [Test]
    public async Task GetById_ReturnsNotFound_WhenPlantDoesNotExist()
    {
        var response = await Client.GetAsync("/api/plant/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }


    [Test]
    public async Task GetAllMultiReferences_ReturnsSuccessfully()
    {
        //Act
        var response = await Client.GetAsync("/api/plant/multi-reference");
        var result = await response.Content.ReadFromJsonAsync<ManyPlantAttributesDto>();

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.Sunlights, Is.Not.Empty);
            Assert.That(result.Phs, Is.Not.Empty);
            Assert.That(result.Moistures, Is.Not.Empty);
            Assert.That(result.Aspects, Is.Not.Empty);
            Assert.That(result.SoilTypes, Is.Not.Empty);
            Assert.That(result.Exposures, Is.Not.Empty);
            Assert.That(result.Habits, Is.Not.Empty);
            Assert.That(result.Seasons, Is.Not.Empty);
            Assert.That(result!.Sunlights.First().Name, Is.EqualTo("Full sun"));
            Assert.That(result.Phs.First().Name, Is.EqualTo("Acid"));
        });
    }

    [Test]
    public async Task GetAllSingleReferenceData_ReturnsSuccessfully()
    {
        //Act
        var response = await Client.GetAsync("/api/plant/single-reference");
        var result = await response.Content.ReadFromJsonAsync<OnePlantAttributesDto>();

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.SpreadTypes, Is.Not.Empty);
            Assert.That(result.HeightTypes, Is.Not.Empty);
            Assert.That(result.TimeToFullHeights, Is.Not.Empty);
            Assert.That(result.HardinessLevels, Is.Not.Empty);
            Assert.That(result.Fragrances, Is.Not.Empty);
            Assert.That(result.Families, Is.Not.Empty);
            Assert.That(result!.Fragrances.First().Name, Is.EqualTo("Sweet"));
            Assert.That(result.Families.First().Name, Is.EqualTo("Araceae"));
        });
    }
}
