using System.Net;
using System.Net.Http.Headers;

namespace PlantAppTests.IntegrationTests.Plants.Controllers.Plants;

public class PlantDeleteTests : IntegrationTestBase
{
    [Test]
    public async Task Delete_DeletesPlantSuccessfully()
    {

        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        var getResponse = await Client.GetAsync("/api/plant/1");

        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Delete_ReturnsNotFound_WhenPlantIdDoesNotExist()
    {

        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/999");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    public async Task Delete_ReturnsForbidden_WhenUserIsNotAdmin()
    {

        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1");

        var token = await GetUserTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    public async Task Delete_ReturnsUnauthorized_WhenUserIsNotAuthorized()
    {
        //Act
        var response = await Client.DeleteAsync("/api/plant/1");

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
