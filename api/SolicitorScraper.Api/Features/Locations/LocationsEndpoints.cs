namespace SolicitorScraper.Api.Features.Locations;

public static class LocationEndpoints
{
    public static IEndpointRouteBuilder MapLocationEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", GetLocations)
        .WithName(nameof(GetLocations));
        routes.MapPost("/", AddLocation)
        .WithName(nameof(AddLocation));
        return routes;
    }

    private static async Task<IResult> AddLocation(AddLocationCommand addLocationCommand, InMemoryLocationRepository locationRepository)
    {
        if (!Location.IsValidName(addLocationCommand.Name))
        {
            return Results.BadRequest($"Invalid location name: '{addLocationCommand.Name}'.");
        }
        Location newLocation = new(Guid.NewGuid(), addLocationCommand.Name);
        if (await locationRepository.GetByNameAsync(newLocation!.Name) is { } locations && locations.Any())
        {
            return Results.Conflict($"A location with the name '{addLocationCommand.Name}' already exists.");
        }
        await locationRepository.AddAsync(newLocation!);
        return Results.Created($"/locations/{newLocation!.Id}", newLocation);
    }

    private static async Task<IResult> GetLocations(InMemoryLocationRepository locationRepository)
    {
        IEnumerable<Location> locations = await locationRepository.GetAsync();
        return Results.Ok(locations.OrderBy(location => location.Name));
    }
}
