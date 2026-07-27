namespace SolicitorScraper.Api.Features.Solicitors;

public class SolicitorsDotComParser
{
    private static readonly ResultPageLayout _layout = new(
        SectionStart: """<div class="result-section">""",
        SectionEnd: """<aside class="sidebar">""",
        ItemStart: """<div class="result-item""");

    private static readonly ResultItemSchema _schema = 
        new(
            Name: new LeadingTextPatternStrategy("""class="h2"""),
            Address: new BetweenPatternStrategy("<address>", "</address>"),
            PhoneNumber: new BetweenPatternStrategy("""href="tel:""", "\""),
            WebsiteUrl: new LinkByLabelPatternStrategy("Website"),
            Email: new LinkByLabelPatternStrategy("Email"),
            Description: new BetweenPatternStrategy("<p>", "</p>"),
            MoreInfoUrl: new AttributePatternStrategy(
                """class="link-map""", "href"),
            QualityMarks: new AttributePatternStrategy(
                """class="greentick""", "title"));
                
    private static readonly ResultItemLocator _locator = new(_layout);
    private static readonly ResultItemParser _itemParser = new(_schema);

    public ParsedResultItem[] ParseSolicitors(string rawHtml)
    {
        return _locator
            .Find(rawHtml)
            .Select(_itemParser.Parse)
            .ToArray();
    }
}
