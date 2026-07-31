namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotSeedDateGenerator(Random random)
{
    public SolicitorSnapshotSeedDates Generate(
        DateTimeOffset utcNow,
        int solicitorCount)
    {
        var earliestDate = utcNow.AddMonths(-3);
        var snapshotDate = Between(earliestDate, utcNow);
        var solicitorDates = Enumerable
            .Range(0, solicitorCount)
            .Select(_ => Between(earliestDate, snapshotDate))
            .ToArray();

        return new SolicitorSnapshotSeedDates(snapshotDate, solicitorDates);
    }

    private DateTimeOffset Between(
        DateTimeOffset earliestDate,
        DateTimeOffset latestDate)
    {
        var rangeInTicks = (latestDate - earliestDate).Ticks;
        var offsetInTicks = random.NextInt64(rangeInTicks + 1);
        return earliestDate.AddTicks(offsetInTicks);
    }
}

public record SolicitorSnapshotSeedDates(
    DateTimeOffset SnapshotDate,
    DateTimeOffset[] SolicitorDates);
