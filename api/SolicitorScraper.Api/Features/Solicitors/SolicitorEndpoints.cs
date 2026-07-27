using Microsoft.AspNetCore.Mvc;
using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public static class SolicitorEndpoints
{
    private const int MaxLocationsAllowedForGetSolicitors = 5;

    public static IEndpointRouteBuilder MapSolicitorEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", GetSolicitors)
        .WithName(nameof(GetSolicitors));
        return routes;
    }

    private static async Task<IResult> GetSolicitors(
        [FromQuery(Name = "locationId")] Guid[] locationIds, 
        SolicitorsDotComClient solicitorsDotComClient, 
        SolicitorsDotComParser solicitorsDotComParser, 
        InMemoryLocationRepository locationsRepository)
    {
        if (locationIds == null || locationIds.Length == 0)
        {
            return Results.BadRequest("No locations provided.");
        }

        var distinctLocationIds = locationIds.Distinct().ToArray();

        if (distinctLocationIds.Length > MaxLocationsAllowedForGetSolicitors)
        {
            return Results.BadRequest("Maximum distinct location IDs exceeded.");
        }

        var locations = await locationsRepository.GetByIdAsync(distinctLocationIds);

        if (locations == null || !locations.Any() || locations.Count() != distinctLocationIds.Length)
        {
            return Results.BadRequest("Invalid location IDs provided.");
        }

        var solicitorHtmlTasks = locations.Select(async location =>
        {
            var html = await solicitorsDotComClient.GetSolicitorsHtmlAsync(location.Name);
            var solicitorResultItems = solicitorsDotComParser.ParseSolicitors(html);

            return solicitorResultItems.Select(s =>
                new SolicitorResult(
                    s.Name,
                    s.Address,
                    s.PhoneNumber,
                    s.WebsiteUrl,
                    s.Email,
                    s.Description,
                    s.MoreInfoUrl,
                    s.QualityMarks,
                    location.Id, 
                    location.Name));
        });

        var solicitorResults = (await Task.WhenAll(solicitorHtmlTasks))
            .SelectMany(results => results)
            .OrderBy(solicitorResult => solicitorResult.LocationName)
            .ThenBy(solicitorResult => solicitorResult.Name);

        return Results.Ok(solicitorResults);
    }
}