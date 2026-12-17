using PlantApp.Domain.Dtos.Plant;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PlantAppTests.IntegrationTests.Plants.Controllers.Plants;

public class PlantCreateTests : IntegrationTestBase
{
    [Test]
    public async Task Create_AddsPlantSuccessfully()
    {
        //Arrange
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

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant")
        {
            Content = JsonContent.Create(plant)
        };

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    [Test]
    public async Task Create_ReturnsNotFound_WhenTimeToFullHeightIdDoesNotExist()
    {
        //Arrange
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            TimeToFullHeightId = 999,
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant")
        {
            Content = JsonContent.Create(plant)
        };

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Create_ReturnsForbidden_WhenUserIsNotAdmin()
    {
        //Arrange
        var plant = new UpsertPlantDto
        {
            BotanicalName = "New Plant",
            CommonName = "Common New Plant",
            IsLowMaintenance = true,
            FragranceId = 1,
            TimeToFullHeightId = 1,
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant")
        {
            Content = JsonContent.Create(plant)
        };

        var token = await GetUserTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
