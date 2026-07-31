namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorSnapshotOptions
{
    public const string ConfigurationSectionName = "SolicitorSnapshots";

    public bool SeedOnStartup { get; set; }
}
