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

    public void Dispose()
    {
        factory.Dispose();
    }

    private record Location(Guid Id, string Name);
}