namespace SolicitorScraper.Api.Features.Locations;

public static class LocationEndpoints
{
    public static IEndpointRouteBuilder MapLocationEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", GetLocations)
        .WithName(nameof(GetLocations));
        return routes;
    }

    private static readonly Location LondonLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"), "London");
    private static readonly Location BirminghamLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000002"), "Birmingham");
    private static readonly Location LeedsLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000003"), "Leeds");
    private static readonly Location ManchesterLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000004"), "Manchester");
    private static readonly Location SheffieldLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000005"), "Sheffield");
    private static readonly Location BradfordLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000006"), "Bradford");
    private static readonly Location LiverpoolLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000007"), "Liverpool");
    private static readonly Location BristolLocation = new(Guid.Parse("00000000-0000-0000-0000-000000000008"), "Bristol");

    private static async Task<IResult> GetLocations()
    {
        Location[] locations = [
            LondonLocation,
            BirminghamLocation,
            LeedsLocation,
            ManchesterLocation,
            SheffieldLocation,
            BradfordLocation,
            LiverpoolLocation,
            BristolLocation
        ];
        return Results.Ok(locations.OrderBy(location => location.Name));
    }
}

internal record Location(Guid Id, string Name);