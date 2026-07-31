namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotReconciler
{
    public SolicitorResult[] Reconcile(
        IEnumerable<SolicitorResult> previousSolicitors,
        IEnumerable<SolicitorResult> currentSolicitors,
        DateTimeOffset addedAt)
    {
        var previousDatesByName = previousSolicitors
            .GroupBy(
                solicitor => solicitor.Name.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Min(solicitor => solicitor.DateAdded),
                StringComparer.OrdinalIgnoreCase);

        return currentSolicitors
            .Select(solicitor => solicitor with
            {
                DateAdded = previousDatesByName.GetValueOrDefault(
                    solicitor.Name.Trim(),
                    addedAt)
            })
            .ToArray();
    }
}
