using SolicitorScraper.Api.Features.Locations;

namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotSeedFileReader
{
    private const string FixturesDirectoryName = "solicitors.com";
    private readonly string fixturesDirectory;

    public SolicitorSnapshotSeedFileReader()
        : this(Path.Combine(
            AppContext.BaseDirectory,
            FixturesDirectoryName))
    {
    }

    public SolicitorSnapshotSeedFileReader(string fixturesDirectory) =>
        this.fixturesDirectory = fixturesDirectory;

    public string GetFixturePath(Location location) =>
        Path.Combine(
            fixturesDirectory,
            $"conveyancing+{location.Name.ToLowerInvariant()}.html");

    public Task<string> ReadAsync(
        Location location,
        CancellationToken cancellationToken) =>
        File.ReadAllTextAsync(GetFixturePath(location), cancellationToken);
}
