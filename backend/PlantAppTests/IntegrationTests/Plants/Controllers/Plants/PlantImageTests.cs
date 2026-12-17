using PlantApp.Domain.Dtos.Plant;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PlantAppTests.IntegrationTests.Plants.Controllers.Plants;

public class PlantImageTests : IntegrationTestBase
{
    [Test]
    public async Task AddImage_SuccessfullyAddsImageToPlant()
    {
        var images = new List<string> { "image1.jpg", "image2.jpg" };

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant/1/images")
        {
            Content = JsonContent.Create(images)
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

        var imageUrls = result!.Images.Select(i => i.Url).ToList();
        Assert.That(imageUrls, Does.Contain("image1.jpg"));
        Assert.That(imageUrls, Does.Contain("image2.jpg"));
    }

    [Test]
    public async Task AddImage_ReturnsNotFound_WhenPlantIdDoesNotExist()
    {
        var images = new List<string> { "image1.jpg", "image2.jpg" };

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant/999/images")
        {
            Content = JsonContent.Create(images)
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
    public async Task AddImage_ReturnsForbidden_WhenUserIsNotAdmin()
    {
        var images = new List<string> { "image1.jpg", "image2.jpg" };
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/plant/1/images")
        {
            Content = JsonContent.Create(images)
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
    public async Task RemoveImage_SuccessfullyRemovesImageFromPlant()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1/images/1");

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

        var imageUrls = result!.Images.Select(i => i.Url).ToList();
        Assert.That(imageUrls, Does.Not.Contain("https://test.com/monstera-1.jpg"));
    }

    [Test]
    public async Task RemoveImage_ReturnsNotFound_WhenPlantIdDoesNotExist()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/999/images/1");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task RemoveImage_ReturnsNotFound_WhenImageIdDoesNotExist()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1/images/999");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task RemoveImage_ReturnsBadRequest_WhenImageDoesNotBelongToPlant()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1/images/5");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task RemoveImage_ReturnsForbidden_WhenUserIsNotAdmin()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/1/images/1");

        var token = await GetUserTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task RemoveImage_ReturnsUnauthorized_WhenUserIsNotAuthorized()
    {
        //Act
        var response = await Client.DeleteAsync("/api/plant/1/images/1");

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task DeleteUnusedImages_DeletesSuccessfully()
    {
        //Act
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/unused-images");

        var token = await GetAdminTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    [Test]
    public async Task DeleteUnusedImages_ReturnsForbidden_WhenUserIsNotAdmin()
    {
        //Act
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/plant/unused-images");

        var token = await GetUserTokenAsync();
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var response = await Client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
