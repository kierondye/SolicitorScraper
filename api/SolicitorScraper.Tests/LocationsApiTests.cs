using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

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
        var client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.ConfigureHttpClientDefaults(client =>
                {
                    client.AddHttpMessageHandler(() => new OutboundHttpStub());
                });            
            });
        }).CreateClient();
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

    [Fact]
    public async Task Post_UnsupportedLocation_ReturnsBadRequestAndLocationCountIsEight()
    {
        // Arrange
        const string ExistingLocationName = "Nowhere";
        var client = CreateFactoryClient();

        // Act
        var addLocationResponse = await client.PostAsJsonAsync(ApiEndpointPath, new AddLocationRequest(ExistingLocationName));
        var getLocationsResponse = await client.GetAsync(ApiEndpointPath);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, addLocationResponse.StatusCode);
        getLocationsResponse.EnsureSuccessStatusCode();
        var locations = await getLocationsResponse.Content.ReadFromJsonAsync<Location[]>();
        Assert.Equal(8, locations?.Length);
    }

    [Fact]
    public async Task Delete_Location_RemovesLocationAndLocationCountIsSeven()
    {
        // Arrange
        Guid locationIdToDelete = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var client = CreateFactoryClient();

        // Act
        var deleteLocationResponse = await client.DeleteAsync($"{ApiEndpointPath}/{locationIdToDelete}");
        var getLocationsResponse = await client.GetAsync(ApiEndpointPath);

        // Assert
        deleteLocationResponse.EnsureSuccessStatusCode();
        getLocationsResponse.EnsureSuccessStatusCode();
        var locations = await getLocationsResponse.Content.ReadFromJsonAsync<Location[]>();
        Assert.NotNull(locations);
        Assert.DoesNotContain(locations, location => location.Id == locationIdToDelete);
        Assert.Equal(7, locations.Length);
    }

    public void Dispose()
    {
        factory.Dispose();
    }

    private record Location(Guid Id, string Name);

    private record AddLocationRequest(string Name);

    /// <summary>
    /// Intercepts HTTP calls and directs www.solicitors.com to local folder.
    /// </summary>
    private sealed class OutboundHttpStub : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Uri uri = request.RequestUri
                ?? throw new InvalidOperationException("Request URI was missing.");

            if (!uri.Host.Equals("www.solicitors.com",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Unexpected outbound HTTP request: {request.Method} {uri}");
            }

            string filename = Path.GetFileName(uri.AbsolutePath);
            string fixturePath = Path.Combine(
                AppContext.BaseDirectory,
                "solicitors.com",
                filename);

            if (!File.Exists(fixturePath))
                return new HttpResponseMessage(HttpStatusCode.NotFound);

            string html = await File.ReadAllTextAsync(
                fixturePath, cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(html, Encoding.UTF8, "text/html")
            };
        }
    }
}