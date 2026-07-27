using System.Net;

namespace SolicitorScraper.Api.Features.Solicitors;

public sealed record LeadingTextPatternStrategy(
    string TagMarker) : IValuePatternStrategy
{
    public string Read(HtmlFragment fragment)
    {
        var value = fragment.Value;

        var marker = value.IndexOf(
            TagMarker,
            StringComparison.OrdinalIgnoreCase);

        if (marker < 0)
            return "";

        var start = value.IndexOf('>', marker) + 1;
        var end = value.IndexOf('<', start);

        return start > 0 && end >= start
            ? WebUtility.HtmlDecode(value[start..end]).Trim()
            : "";
    }
}
