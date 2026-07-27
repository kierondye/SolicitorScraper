namespace SolicitorScraper.Api.Features.Solicitors;

public sealed record AttributePatternStrategy(
    string TagMarker,
    string AttributeName) : IValuePatternStrategy
{
    public string Read(HtmlFragment fragment)
    {
        var source = fragment.Value;

        var marker = source.IndexOf(
            TagMarker,
            StringComparison.OrdinalIgnoreCase);

        if (marker < 0)
            return "";

        var tagStart = source.LastIndexOf('<', marker);
        var tagEnd = source.IndexOf('>', marker);

        if (tagStart < 0 || tagEnd < 0)
            return "";

        return HtmlTagAttributes.Read(
            source[tagStart..(tagEnd + 1)],
            AttributeName);
    }
}
