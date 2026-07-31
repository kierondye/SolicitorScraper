using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SolicitorScraper.Api.Features.Shared;

public class SolicitorsApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory;

    private const string ApiEndpointPath = "/api/solicitors";

    public SolicitorsApiTests()
    {
        factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, configuration) =>
                {
                    configuration.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["SolicitorSnapshots:SeedOnStartup"] = "false"
                    });
                });
            });
    }

    private HttpClient CreateFactoryClient(TimeProvider? timeProvider = null)
    {
        var client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.ConfigureHttpClientDefaults(client =>
                {
                    client.AddHttpMessageHandler(() => new OutboundHttpStub());
                });

                if (timeProvider is not null)
                {
                    services.RemoveAll<TimeProvider>();
                    services.AddSingleton(timeProvider);
                }
            });
        }).CreateClient();
        return client;
    }

    [Theory]
    [InlineData(0, HttpStatusCode.BadRequest)]
    [InlineData(1, HttpStatusCode.OK)]
    [InlineData(5, HttpStatusCode.OK)]
    [InlineData(6, HttpStatusCode.BadRequest)]
    public async Task Get_WithNumberOfLocations_ReturnsExpected(int numberOfLocations, HttpStatusCode expectedStatusCode)
    {
        Guid[] defaultLocationIds = [
            InMemoryLocationRepository.BirminghamLocation.Id, 
            InMemoryLocationRepository.BradfordLocation.Id, 
            InMemoryLocationRepository.BristolLocation.Id, 
            InMemoryLocationRepository.LeedsLocation.Id, 
            InMemoryLocationRepository.LiverpoolLocation.Id, 
            InMemoryLocationRepository.LondonLocation.Id, 
            InMemoryLocationRepository.ManchesterLocation.Id, 
            InMemoryLocationRepository.SheffieldLocation.Id
        ];
        // Arrange
        var client = CreateFactoryClient();

        // Act
        var response = await client.GetAsync(
            $"{ApiEndpointPath}?{string.Join("&", defaultLocationIds.Take(numberOfLocations)
            .Select(location => $"locationId={location}"))}");

        // Assert
        Assert.Equal(expectedStatusCode, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithInvalidLocations_ReturnsBadRequest()
    {
        // Arrange
        var client = CreateFactoryClient();

        // Act
        var response = await client.GetAsync($"{ApiEndpointPath}?locationId={Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(
        "Morrish Solicitors LLP", 
        "1st Floor Malik House, 29 Manor Row, Bradford, West Yorkshire BD1 4P",
        "03333449600",
        "https://www.morrishsolicitors.com/",
        "/enquiry-form.asp?SiD=NTI5NTE&DiD=MTky", 
        "one of the leading residential property solicitors in Leeds a", 
        "/morrish-solicitors-llp.html",
        "Morrish Solicitors LLP hold the following quality marks: \r\nLexcel\r\nThe Law Society Conveyancing Quality Scheme. ", 
        "Bradford")]
    [InlineData(
        "Eatons", 
        "The Old Library, 34 Darley Street, Bradford, West Yorkshire BD1 3LH",
        "01274728327",
        "http://www.eatons-solicitors.co.uk/",
        "/enquiry-form.asp?SiD=NDgxNTg&DiD=MTky", 
        "At Eatons, our property experts are ready to offer their skills and experience to help.", 
        "/eatons.html",
        "Eatons hold the following quality marks: \r\nThe Law Society Conveyancing Quality Scheme. ", 
        "Bradford")]
    [InlineData(
        "Woodhall Solicitors", 
        "202 Keighley Road, Bradford, West Yorkshire BD9 4JZ",
        "01274888001",
        "",
        "", 
        "", 
        "/woodhall-solicitors.html",
        "", 
        "Bradford")]
    [InlineData(
        "QualitySolicitors",
        "Qualitysolicitors, Expert Legal Advice For Individuals And Businesses, In Over 100 Locations,",
        "08082782864",
        "https://www.qualitysolicitors.com",
        "/enquiry-form.asp?SiD=NTgzNDg&DiD=MTky",
        "If you are buying, selling, or remortgaging your home and need a Conveyancing Solicitor in Manchester, we can help. For fixed-fee quotes, email or call us today.",
        "/qualitysolicitors.html",
        "",
        "Manchester")]
    [InlineData(
        "Abacus solicitors",
        "Reedham House, 31-33 King Street West, Manchester, Lancashire M3 2PN",
        "01618330044",
        "",
        "",
        "We will make sure your transaction runs as smoothly and efficiently as possible, whether you’re buying, selling, re-mortgaging or investing.",
        "/abacus-solicitors.html",
        "",
        "Manchester")]
    [InlineData(
        "MI Soliciitors",
        "Cornwall Buildings,, 45 Newhall Street,, , Birmingham B3 3QR",
        "01213567930",
        "",
        "",
        "",
        "/mi-solic2tors.html",
        "",
        "Manchester")]
    public async Task Get_WithBradfordAndManchester_ReturnsResultsContaining(
        string expectedName, string expectedAddress, string expectedPhoneNumber, 
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription, 
        string expectedMoreInfoUrl, string expectedQualityMarks, 
        string expectedLocationName)
    {
        Guid expectedLocationId = GetLocationId(expectedLocationName);
        var expectedSolicitor = new SolicitorResult(
            Name: expectedName,
            Address: expectedAddress,
            PhoneNumber: expectedPhoneNumber,
            WebsiteUrl: expectedWebsiteUrl,
            Email: expectedEmail,
            Description: expectedDescription,
            MoreInfoUrl: expectedMoreInfoUrl,
            QualityMarks: expectedQualityMarks, 
            expectedLocationId, 
            expectedLocationName);
        var client = CreateFactoryClient();

        // Act
        var response = await client.GetAsync(
            $"{ApiEndpointPath}?locationId={
                InMemoryLocationRepository.BradfordLocation.Id
            }&locationId={
                InMemoryLocationRepository.ManchesterLocation.Id
            }");

        // Assert
        response.EnsureSuccessStatusCode();
        var solicitorsResponse = await response.Content.ReadFromJsonAsync<SolicitorsResponse>();
        Assert.NotNull(solicitorsResponse);
        Assert.Contains(expectedSolicitor, solicitorsResponse.Solicitors);

        Guid GetLocationId(string locationName)
        {
            var matchingLocations = InMemoryLocationRepository
                .DefaultLocations
                .Where(location => location.Name == locationName)
                .ToArray();

            if (matchingLocations.Length < 1) 
                throw new ArgumentException($"{locationName} is not a default location.");

            if (matchingLocations.Length > 1) 
                throw new ArgumentException($"{locationName} is not a unique default location.");

            return matchingLocations.Single().Id;
        }
    }

    [Fact]
    public async Task Get_WithValidLocation_ReturnsObjectContainingSolicitorsArray()
    {
        var client = CreateFactoryClient();

        var response = await client.GetAsync(
            $"{ApiEndpointPath}?locationId={InMemoryLocationRepository.BristolLocation.Id}");

        response.EnsureSuccessStatusCode();
        using var responseJson = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync());
        Assert.Equal(JsonValueKind.Object, responseJson.RootElement.ValueKind);
        Assert.Equal(
            JsonValueKind.Array,
            responseJson.RootElement.GetProperty("solicitors").ValueKind);
    }

    [Fact]
    public async Task Get_WithSnapshotYoungerThan24Hours_ReturnsSameSnapshotDate()
    {
        var timeProvider = new SettableTimeProvider(
            new DateTimeOffset(
                2026, 7, 30, 12, 34, 56, TimeSpan.Zero));
        var client = CreateFactoryClient(timeProvider);
        var endpoint = $"{ApiEndpointPath}?locationId={
            InMemoryLocationRepository.BristolLocation.Id}";

        var firstResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        timeProvider.UtcNow = timeProvider.UtcNow.AddHours(24).AddTicks(-1);

        var secondResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        Assert.NotNull(firstResponse);
        Assert.NotNull(secondResponse);
        var snapshotDate = Assert.Single(
            firstResponse.Solicitors
                .Select(solicitor => solicitor.DateAdded)
                .Distinct());
        Assert.All(
            secondResponse.Solicitors,
            solicitor => Assert.Equal(snapshotDate, solicitor.DateAdded));
    }

    [Fact]
    public async Task Get_WithSnapshotExactly24HoursOld_PreservesSolicitorDates()
    {
        var firstSnapshotDate = new DateTimeOffset(
            2026, 7, 30, 12, 34, 56, TimeSpan.Zero);
        var refreshedSnapshotDate = firstSnapshotDate.AddHours(24);
        var timeProvider = new SettableTimeProvider(firstSnapshotDate);
        var client = CreateFactoryClient(timeProvider);
        var endpoint = $"{ApiEndpointPath}?locationId={
            InMemoryLocationRepository.BristolLocation.Id}";

        await client.GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        timeProvider.UtcNow = refreshedSnapshotDate;

        var refreshedResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        Assert.NotNull(refreshedResponse);
        Assert.All(
            refreshedResponse.Solicitors,
            solicitor => Assert.Equal(
                firstSnapshotDate,
                solicitor.DateAdded));
    }

    [Fact]
    public async Task Get_WithSnapshotOlderThan24Hours_ReplacesCachedSnapshot()
    {
        var firstSnapshotDate = new DateTimeOffset(
            2026, 7, 30, 12, 34, 56, TimeSpan.Zero);
        var refreshedSnapshotDate = firstSnapshotDate.AddHours(25);
        var timeProvider = new SettableTimeProvider(firstSnapshotDate);
        var client = CreateFactoryClient(timeProvider);
        var endpoint = $"{ApiEndpointPath}?locationId={
            InMemoryLocationRepository.BristolLocation.Id}";

        await client.GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        timeProvider.UtcNow = refreshedSnapshotDate;
        var refreshedResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        timeProvider.UtcNow = refreshedSnapshotDate.AddHours(1);
        var cachedResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(endpoint);

        Assert.NotNull(refreshedResponse);
        Assert.NotNull(cachedResponse);
        Assert.All(
            refreshedResponse.Solicitors,
            solicitor => Assert.Equal(
                firstSnapshotDate,
                solicitor.DateAdded));
        Assert.All(
            cachedResponse.Solicitors,
            solicitor => Assert.Equal(
                firstSnapshotDate,
                solicitor.DateAdded));
    }

    [Fact]
    public async Task Get_WithCachedAndNewLocation_ReturnsTheirSnapshotDates()
    {
        var firstSnapshotDate = new DateTimeOffset(
            2026, 7, 30, 12, 34, 56, TimeSpan.Zero);
        var secondSnapshotDate = firstSnapshotDate.AddHours(23);
        var timeProvider = new SettableTimeProvider(firstSnapshotDate);
        var client = CreateFactoryClient(timeProvider);

        var firstResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(
                $"{ApiEndpointPath}?locationId={
                    InMemoryLocationRepository.BristolLocation.Id}");

        timeProvider.UtcNow = secondSnapshotDate;

        var secondResponse = await client
            .GetFromJsonAsync<SnapshotSolicitorsResponse>(
                $"{ApiEndpointPath}?locationId={
                    InMemoryLocationRepository.BristolLocation.Id
                }&locationId={
                    InMemoryLocationRepository.LeedsLocation.Id}");

        Assert.NotNull(firstResponse);
        Assert.NotNull(secondResponse);
        Assert.All(
            firstResponse.Solicitors,
            solicitor => Assert.Equal(
                firstSnapshotDate,
                solicitor.DateAdded));
        Assert.All(
            secondResponse.Solicitors.Where(
                solicitor => solicitor.LocationId
                    == InMemoryLocationRepository.BristolLocation.Id),
            solicitor => Assert.Equal(
                firstSnapshotDate,
                solicitor.DateAdded));
        Assert.All(
            secondResponse.Solicitors.Where(
                solicitor => solicitor.LocationId
                    == InMemoryLocationRepository.LeedsLocation.Id),
            solicitor => Assert.Equal(
                secondSnapshotDate,
                solicitor.DateAdded));
    }

    public void Dispose()
    {
        factory.Dispose();
    }

    public record SolicitorResult(
        string Name, string Address, string PhoneNumber, string WebsiteUrl, 
        string Email, string Description, string MoreInfoUrl, string QualityMarks, 
        Guid LocationId, string LocationName);

    public record SolicitorsResponse(SolicitorResult[] Solicitors);
    public record SnapshotSolicitorResult(
        Guid LocationId,
        DateTimeOffset DateAdded);

    public record SnapshotSolicitorsResponse(
        SnapshotSolicitorResult[] Solicitors);

    private sealed class SettableTimeProvider(DateTimeOffset utcNow)
        : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; } = utcNow;

        public override DateTimeOffset GetUtcNow() => UtcNow;
    }

}