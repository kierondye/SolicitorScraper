namespace SolicitorScraper.Api.Features.Solicitors;

public record SolicitorResult(
    string Name, string Address, string PhoneNumber, string WebsiteUrl, 
    string Email, string Description, string MoreInfoUrl, string QualityMarks, 
    Guid LocationId, string LocationName);
