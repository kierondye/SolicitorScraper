using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SolicitorScraper.Api.Features.Shared;
using SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotSeederTests
{
    [Fact]
    public async Task StartAsync_WhenDisabled_DoesNotPopulateRepository()
    {
        var repository = new InMemorySolicitorSnapshotRepository();
        var seeder = new SolicitorSnapshotSeeder(
            Options.Create(new SolicitorSnapshotOptions
            {
                SeedOnStartup = false
            }),
            repository,
            new SolicitorsDotComParser(),
            new SolicitorSnapshotSeedDateGenerator(new Random(12345)),
            new SolicitorSnapshotSeedFileReader(),
            new FixedTimeProvider());

        await seeder.StartAsync(CancellationToken.None);

        foreach (var location in InMemoryLocationRepository.DefaultLocations)
        {
            Assert.Null(await repository.GetAsync(location.Id));
        }
    }

    [Fact]
    public async Task StartAsync_WithMissingFixture_ReportsLocationAndPath()
    {
        var missingDirectory = Path.Combine(
            Path.GetTempPath(),
            $"missing-solicitor-fixtures-{Guid.NewGuid()}");
        var fileReader = new SolicitorSnapshotSeedFileReader(
            missingDirectory);
        var seeder = new SolicitorSnapshotSeeder(
            Options.Create(new SolicitorSnapshotOptions
            {
                SeedOnStartup = true
            }),
            new InMemorySolicitorSnapshotRepository(),
            new SolicitorsDotComParser(),
            new SolicitorSnapshotSeedDateGenerator(new Random(12345)),
            fileReader,
            new FixedTimeProvider());
        var expectedPath = fileReader.GetFixturePath(
            InMemoryLocationRepository.LondonLocation);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => seeder.StartAsync(CancellationToken.None));

        Assert.Contains("London", exception.Message);
        Assert.Contains(expectedPath, exception.Message);
        Assert.IsAssignableFrom<IOException>(exception.InnerException);
    }

    [Fact]
    public async Task ApplicationStartup_WhenEnabled_PopulatesDefaultLocations()
    {
        var utcNow = new DateTimeOffset(
            2026, 7, 31, 12, 0, 0, TimeSpan.Zero);
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<TimeProvider>();
                    services.AddSingleton<TimeProvider>(
                        new FixedTimeProvider(utcNow));
                    services.RemoveAll<Random>();
                    services.AddSingleton(new Random(12345));
                });
            });
        using var client = factory.CreateClient();
        var repository = factory.Services
            .GetRequiredService<InMemorySolicitorSnapshotRepository>();
        var earliestDate = utcNow.AddMonths(-3);

        foreach (var location in InMemoryLocationRepository.DefaultLocations)
        {
            var snapshot = await repository.GetAsync(location.Id);

            Assert.NotNull(snapshot);
            Assert.Equal(location.Id, snapshot.LocationId);
            Assert.NotEmpty(snapshot.Solicitors);
            Assert.InRange(
                snapshot.DateAdded,
                earliestDate,
                utcNow);
            Assert.All(snapshot.Solicitors, solicitor =>
            {
                Assert.Equal(location.Id, solicitor.LocationId);
                Assert.Equal(location.Name, solicitor.LocationName);
                Assert.InRange(
                    solicitor.DateAdded,
                    earliestDate,
                    snapshot.DateAdded);
            });
        }
    }

    private sealed class FixedTimeProvider(
        DateTimeOffset? utcNow = null) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            utcNow ?? DateTimeOffset.UnixEpoch;
    }
}
