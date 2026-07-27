using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Locations;

public static class LocationEndpoints
{
    public static IEndpointRouteBuilder MapLocationEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", GetLocations)
        .WithName(nameof(GetLocations));
        routes.MapPost("/", AddLocation)
        .WithName(nameof(AddLocation));
        routes.MapDelete("/{id:guid}", DeleteLocation)
        .WithName(nameof(DeleteLocation));
        return routes;
    }

    private static async Task<IResult> DeleteLocation(Guid id, InMemoryLocationRepository locationRepository)
    {
        await locationRepository.RemoveAsync(id);
        return Results.NoContent();
    }

    private static async Task<IResult> AddLocation(AddLocationCommand addLocationCommand, InMemoryLocationRepository locationRepository, SolicitorsDotComClient solicitorsDotComClient)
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
        if (await solicitorsDotComClient.ValidateLocationNameAsync(newLocation!.Name) is { } validationResult && !validationResult.IsValid)
        {
            return Results.BadRequest($"Unsupported location name: '{addLocationCommand.Name}'.");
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
