using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SolicitorScraper.Tests;

public class LocationApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory;

    private const string ApiEndpointPath = "/api/locations";

    public LocationApiTests()
    {
        factory = new WebApplicationFactory<Program>();
    }

    private HttpClient CreateFactoryClient()
    {
        var client = factory.CreateClient();
        return client;
    }

    [Theory]
    [InlineData("London")]
    [InlineData("Birmingham")]
    [InlineData("Leeds")]
    [InlineData("Manchester")]
    [InlineData("Sheffield")]
    [InlineData("Bradford")]
    [InlineData("Liverpool")]
    [InlineData("Bristol")]
    public async Task Get_DefaultLocations_Contains(string locationName)
    {
        // Arrange
        var client = CreateFactoryClient();

        // Act
        var response = await client.GetAsync(ApiEndpointPath);

        // Assert
        response.EnsureSuccessStatusCode();
        var locations = await response.Content.ReadFromJsonAsync<Location[]>();
        Assert.NotNull(locations);
        Assert.Contains(locations, location => location.Name == locationName);
    }

    [Fact]
    public async Task Get_DefaultLocations_CountIsEight()
    {
        // Arrange
        var client = CreateFactoryClient();

        // Act
        var response = await client.GetAsync(ApiEndpointPath);

        // Assert
        response.EnsureSuccessStatusCode();
        var locations = await response.Content.ReadFromJsonAsync<Location[]>();
        Assert.NotNull(locations);
        Assert.Equal(8, locations.Length);
    }

    [Fact]
    public async Task Post_NewLocation_AddsNewLocationAndLocationCountIsNine()
    {
        // Arrange
        const string NewLocationName = "Brighton";
        HttpClient client = CreateFactoryClient();

        // Act
        var addLocationResponse = await client.PostAsJsonAsync(ApiEndpointPath, new AddLocationRequest(NewLocationName));
        var getLocationsResponse = await client.GetAsync(ApiEndpointPath);

        // Assert
        addLocationResponse.EnsureSuccessStatusCode();
        getLocationsResponse.EnsureSuccessStatusCode();
        var location = await addLocationResponse.Content.ReadFromJsonAsync<Location>();
        var locations = await getLocationsResponse.Content.ReadFromJsonAsync<Location[]>();
        Assert.Equal(NewLocationName, location?.Name);
        Assert.Equal(9, locations?.Length);
    }

    [Fact]
    public async Task Post_DuplicateLocation_ReturnsConflictAndLocationCountIsEight()
    {
        // Arrange
        const string ExistingLocationName = "London";
        var client = CreateFactoryClient();

        // Act
        var addLocationResponse = await client.PostAsJsonAsync(ApiEndpointPath, new AddLocationRequest(ExistingLocationName));
        var getLocationsResponse = await client.GetAsync(ApiEndpointPath);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Conflict, addLocationResponse.StatusCode);
        getLocationsResponse.EnsureSuccessStatusCode();
        var locations = await getLocationsResponse.Content.ReadFromJsonAsync<Location[]>();
        Assert.Equal(8, locations?.Length);
    }



    public void Dispose()
    {
        factory.Dispose();
    }

    private record Location(Guid Id, string Name);

    private record AddLocationRequest(string Name);
}