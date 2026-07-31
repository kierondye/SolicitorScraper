using SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotSeedDateGeneratorTests
{
    [Fact]
    public void Generate_ReturnsChronologicallyConsistentDatesWithinThreeMonths()
    {
        var utcNow = new DateTimeOffset(
            2026, 7, 31, 12, 0, 0, TimeSpan.Zero);
        var earliestDate = utcNow.AddMonths(-3);
        var generator = new SolicitorSnapshotSeedDateGenerator(
            new Random(12345));

        var dates = generator.Generate(utcNow, 100);

        Assert.InRange(
            dates.SnapshotDate,
            earliestDate,
            utcNow);
        Assert.Equal(100, dates.SolicitorDates.Length);
        Assert.All(dates.SolicitorDates, solicitorDate =>
        {
            Assert.InRange(
                solicitorDate,
                earliestDate,
                dates.SnapshotDate);
        });
    }
}
