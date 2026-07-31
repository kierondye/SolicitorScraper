using SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotReconcilerTests
{
    private readonly SolicitorSnapshotReconciler reconciler = new();

    private static readonly DateTimeOffset OriginalDate =
        new(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset RefreshDate = OriginalDate.AddDays(2);

    [Fact]
    public void Reconcile_WithMatchingNormalizedName_PreservesDateAndCurrentFields()
    {
        var previous = Result(
            "  Example Solicitors  ",
            OriginalDate,
            address: "Old address");
        var current = Result(
            "example solicitors",
            RefreshDate,
            address: "New address");

        var result = Assert.Single(
            reconciler.Reconcile(
                [previous],
                [current],
                RefreshDate));

        Assert.Equal(OriginalDate, result.DateAdded);
        Assert.Equal(current.Name, result.Name);
        Assert.Equal(current.Address, result.Address);
    }

    [Fact]
    public void Reconcile_WithNewName_AssignsRefreshDate()
    {
        var result = Assert.Single(
            reconciler.Reconcile(
                [Result("Existing", OriginalDate)],
                [Result("New solicitor", OriginalDate)],
                RefreshDate));

        Assert.Equal(RefreshDate, result.DateAdded);
    }

    [Fact]
    public void Reconcile_WithDuplicateNormalizedNames_PreservesEarliestDate()
    {
        var earliestDate = OriginalDate.AddDays(-1);

        var result = Assert.Single(
            reconciler.Reconcile(
                [
                    Result("Example", OriginalDate),
                    Result(" example ", earliestDate)
                ],
                [Result("EXAMPLE", RefreshDate)],
                RefreshDate));

        Assert.Equal(earliestDate, result.DateAdded);
    }

    [Fact]
    public void Reconcile_WithRemovedName_DoesNotReturnIt()
    {
        var results = reconciler.Reconcile(
            [Result("Removed", OriginalDate)],
            [Result("Remaining", OriginalDate)],
            RefreshDate);

        var result = Assert.Single(results);
        Assert.Equal("Remaining", result.Name);
    }

    [Fact]
    public void Reconcile_WithNameReappearingAfterAbsence_AssignsNewDate()
    {
        var emptySnapshot = reconciler.Reconcile(
            [Result("Example", OriginalDate)],
            [],
            RefreshDate);
        var reappearedAt = RefreshDate.AddDays(2);

        var result = Assert.Single(
            reconciler.Reconcile(
                emptySnapshot,
                [Result("Example", OriginalDate)],
                reappearedAt));

        Assert.Equal(reappearedAt, result.DateAdded);
    }

    [Fact]
    public void Reconcile_WithWhitespaceOnlyNames_MatchesIgnoringWhitespace()
    {
        var result = Assert.Single(
            reconciler.Reconcile(
                [Result(" ", OriginalDate)],
                [Result("\t", RefreshDate)],
                RefreshDate));

        Assert.Equal(OriginalDate, result.DateAdded);
    }

    private static SolicitorResult Result(
        string name,
        DateTimeOffset dateAdded,
        string address = "Address") =>
        new(
            name,
            address,
            "Phone",
            "Website",
            "Email",
            "Description",
            "More info",
            "Quality marks",
            Guid.NewGuid(),
            "Location",
            dateAdded);
}

