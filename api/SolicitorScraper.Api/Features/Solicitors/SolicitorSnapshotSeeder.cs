using Microsoft.Extensions.Options;
using SolicitorScraper.Api.Features.Locations;
using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotSeeder(
    IOptions<SolicitorSnapshotOptions> options,
    InMemorySolicitorSnapshotRepository snapshotsRepository,
    SolicitorsDotComParser parser,
    SolicitorSnapshotSeedDateGenerator dateGenerator,
    SolicitorSnapshotSeedFileReader fileReader,
    TimeProvider timeProvider) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.SeedOnStartup)
        {
            return;
        }

        var utcNow = timeProvider.GetUtcNow();

        foreach (var location in InMemoryLocationRepository.DefaultLocations)
        {
            await SeedLocationAsync(location, utcNow, cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;

    private async Task SeedLocationAsync(
        Location location,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        var fixturePath = fileReader.GetFixturePath(location);

        try
        {
            var html = await fileReader.ReadAsync(location, cancellationToken);
            var parsedSolicitors = parser.ParseSolicitors(html);
            var dates = dateGenerator.Generate(
                utcNow,
                parsedSolicitors.Length);
            var solicitors = parsedSolicitors
                .Select((solicitor, index) => new SolicitorResult(
                    solicitor.Name,
                    solicitor.Address,
                    solicitor.PhoneNumber,
                    solicitor.WebsiteUrl,
                    solicitor.Email,
                    solicitor.Description,
                    solicitor.MoreInfoUrl,
                    solicitor.QualityMarks,
                    location.Id,
                    location.Name,
                    dates.SolicitorDates[index]))
                .ToArray();

            await snapshotsRepository.AddAsync(new SolicitorSnapshot(
                location.Id,
                dates.SnapshotDate,
                solicitors));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Failed to seed solicitor snapshot for location " +
                $"'{location.Name}' from '{fixturePath}'.",
                exception);
        }
    }
}
