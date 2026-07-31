using Microsoft.AspNetCore.Mvc;
using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public static class SolicitorEndpoints
{
    private const int MaxLocationsAllowedForGetSolicitors = 5;
    private static readonly TimeSpan SnapshotLifetime = TimeSpan.FromHours(24);

    public static IEndpointRouteBuilder MapSolicitorEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", GetSolicitors)
        .WithName(nameof(GetSolicitors));
        return routes;
    }

    private static async Task<IResult> GetSolicitors(
        [FromQuery(Name = "locationId")] Guid[] locationIds, 
        InMemoryLocationRepository locationsRepository,
        InMemorySolicitorSnapshotRepository snapshotsRepository,
        SolicitorsDotComClient solicitorsDotComClient,
        SolicitorsDotComParser solicitorsDotComParser,
        SolicitorSnapshotReconciler snapshotReconciler,
        TimeProvider timeProvider)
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

        var snapshotTasks = locations.Select(async location =>
        {
            // Impure: query the snapshot store.
            var existingSnapshot = await snapshotsRepository
                .GetAsync(location.Id);
            var utcNow = timeProvider.GetUtcNow();

            // A cache hit requires no further effects.
            if (existingSnapshot is not null
                && utcNow - existingSnapshot.DateAdded < SnapshotLifetime)
            {
                return existingSnapshot;
            }

            // Impure: retrieve source data.
            var html = await solicitorsDotComClient
                .GetSolicitorsHtmlAsync(location.Name);

            // Pure: transform explicit inputs into a snapshot.
            var parsedSolicitors = solicitorsDotComParser
                .ParseSolicitors(html)
                .Select(solicitor => new SolicitorResult(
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
                    utcNow))
                .ToArray();
            var solicitors = snapshotReconciler.Reconcile(
                existingSnapshot?.Solicitors ?? [],
                parsedSolicitors,
                utcNow);
            var newSnapshot = new SolicitorSnapshot(
                location.Id,
                utcNow,
                solicitors);

            // Impure: store the completed snapshot.
            await snapshotsRepository.AddAsync(newSnapshot);
            return newSnapshot;
        });

        var solicitorResults = (await Task.WhenAll(snapshotTasks))
            .SelectMany(snapshot => snapshot.Solicitors)
            .OrderBy(solicitorResult => solicitorResult.LocationName)
            .ThenBy(solicitorResult => solicitorResult.Name)
            .ToArray();

        return Results.Ok(new SolicitorsResponse(solicitorResults));
    }
}