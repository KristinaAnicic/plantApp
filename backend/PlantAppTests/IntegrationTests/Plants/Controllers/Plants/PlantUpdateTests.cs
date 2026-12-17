using PlantApp.Domain.Dtos.Plant;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PlantAppTests.IntegrationTests.Plants.Controllers.Plants;

public class PlantUpdateTests : IntegrationTestBase
{
    [Test]
    public async Task Update_UpdatesPlantSuccessfully()
    {
        var updatePlant = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 2
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/1")
        {
            Content = JsonContent.Create(updatePlant)
        };

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var getResponse = await Client.GetAsync("/api/plant/1");
        var result = await getResponse.Content.ReadFromJsonAsync<PlantGetDto>();

        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result!.BotanicalName, Is.EqualTo("Updated Plant"));
            Assert.That(result.CommonName, Is.EqualTo("Updated Common Plant"));
            Assert.That(result.IsLowMaintenance, Is.True);
            Assert.That(result.TimeToFullHeight.Id, Is.EqualTo(5));
        });
    }

    [Test]
    public async Task Update_ReturnsBadRequest_WhenUpdateIdDoesNotMatchQueryId()
    {
        var updatePlant = new UpsertPlantDto
        {
            Id = 2,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 12
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/1")
        {
            Content = JsonContent.Create(updatePlant)
        };

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Update_ReturnsNotFound_WhenPlantIdDoesNotExist()
    {
        var updatePlant = new UpsertPlantDto
        {
            Id = 999,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 12
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/999")
        {
            Content = JsonContent.Create(updatePlant)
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
    public async Task Update_ReturnsBadRequest_WhenUpdateIsNull()
    {
        UpsertPlantDto? updatePlant = null;

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/1")
        {
            Content = JsonContent.Create(updatePlant)
        };

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Update_ReturnsForbidden_WhenUserIsNotAdmin()
    {
        var updatePlant = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 12
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/1")
        {
            Content = JsonContent.Create(updatePlant)
        };

        var token = await GetUserTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task Update_ReturnsUnauthorized_WhenUserIsNotAuthenticated()
    {
        var updatePlant = new UpsertPlantDto
        {
            Id = 1,
            BotanicalName = "Updated Plant",
            CommonName = "Updated Common Plant",
            IsLowMaintenance = true,
            TimeToFullHeightId = 5,
            SoilTypes = new List<int> { 1, 2 },
            SynonymParentPlantId = 12
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "/api/plant/1")
        {
            Content = JsonContent.Create(updatePlant)
        };

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }
}
