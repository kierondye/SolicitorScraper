using System.Collections.Concurrent;

namespace SolicitorScraper.Api.Features.Locations;


public static class LocationServices
{
    public static IServiceCollection AddLocationServices(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryLocationRepository>();
        return services;
    }
}

public class InMemoryLocationRepository
{
    private static readonly Location LondonLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"), "London");
    private static readonly Location BirminghamLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000002"), "Birmingham");
    private static readonly Location LeedsLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000003"), "Leeds");
    private static readonly Location ManchesterLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000004"), "Manchester");
    private static readonly Location SheffieldLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000005"), "Sheffield");
    private static readonly Location BradfordLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000006"), "Bradford");
    private static readonly Location LiverpoolLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000007"), "Liverpool");
    private static readonly Location BristolLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000008"), "Bristol");

    public static readonly Location[] DefaultLocations = [
        LondonLocation,
        BirminghamLocation,
        LeedsLocation,
        ManchesterLocation,
        SheffieldLocation,
        BradfordLocation,
        LiverpoolLocation,
        BristolLocation
    ];

    private readonly ConcurrentDictionary<Guid, Location> _locationIdDictionary;
    private readonly object _lock = new();

    public InMemoryLocationRepository()
    {
        List<Location> _locations = [.. DefaultLocations];

        _locationIdDictionary = new ConcurrentDictionary<Guid, Location>(_locations.ToDictionary(l => l.Id, l => l));
    }

    public Task<IEnumerable<Location>> GetAsync()
    {
        return Task.FromResult<IEnumerable<Location>>(_locationIdDictionary.Values);
    }

    public Task AddAsync(Location location)
    {
        lock (_lock)
        {
            if (_locationIdDictionary.ContainsKey(location.Id))
            {
                throw new InvalidOperationException($"A location with the ID '{location.Id}' already exists.");
            }
            if (_locationIdDictionary.Values.Any(l => l.Name.Equals(location.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"A location with the name '{location.Name}' already exists.");
            }
            _locationIdDictionary.TryAdd(location.Id, location);
        }
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Location>> GetByNameAsync(string name)
    {
        var locations = _locationIdDictionary.Values.Where(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(locations);
    }
}