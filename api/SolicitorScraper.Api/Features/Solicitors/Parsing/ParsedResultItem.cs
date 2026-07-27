namespace SolicitorScraper.Api.Features.Solicitors;

public record ParsedResultItem(string Name, string Address, string PhoneNumber, 
    string WebsiteUrl, string Email, string Description, 
    string MoreInfoUrl, string QualityMarks);