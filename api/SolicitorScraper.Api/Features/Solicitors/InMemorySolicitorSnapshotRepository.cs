using System.Collections.Concurrent;

namespace SolicitorScraper.Api.Features.Solicitors;

public class InMemorySolicitorSnapshotRepository
{
    private readonly ConcurrentDictionary<Guid, SolicitorSnapshot>
        _snapshots = new();

    public Task<SolicitorSnapshot?> GetAsync(Guid locationId)
    {
        _snapshots.TryGetValue(locationId, out var snapshot);
        return Task.FromResult(snapshot);
    }

    public Task AddAsync(SolicitorSnapshot snapshot)
    {
        _snapshots[snapshot.LocationId] = snapshot;
        return Task.CompletedTask;
    }
}
