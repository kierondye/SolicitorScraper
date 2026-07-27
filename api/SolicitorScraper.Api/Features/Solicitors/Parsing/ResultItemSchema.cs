namespace SolicitorScraper.Api.Features.Solicitors;

public sealed record ResultItemSchema(
    IValuePatternStrategy Name,
    IValuePatternStrategy Address,
    IValuePatternStrategy PhoneNumber,
    IValuePatternStrategy WebsiteUrl,
    IValuePatternStrategy Email,
    IValuePatternStrategy Description,
    IValuePatternStrategy MoreInfoUrl,
    IValuePatternStrategy QualityMarks);
