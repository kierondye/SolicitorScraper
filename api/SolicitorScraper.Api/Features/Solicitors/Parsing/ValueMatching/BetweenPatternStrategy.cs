using System.Net;

namespace SolicitorScraper.Api.Features.Solicitors;

public sealed record BetweenPatternStrategy(
    string StartMarker,
    string EndMarker) : IValuePatternStrategy
{
    public string Read(HtmlFragment fragment)
    {
        var source = fragment.Value;

        var start = source.IndexOf(
            StartMarker,
            StringComparison.OrdinalIgnoreCase);

        if (start < 0)
            return "";

        start += StartMarker.Length;

        var end = source.IndexOf(
            EndMarker,
            start,
            StringComparison.OrdinalIgnoreCase);

        return end < 0
            ? ""
            : WebUtility.HtmlDecode(source[start..end]).Trim();
    }
}
