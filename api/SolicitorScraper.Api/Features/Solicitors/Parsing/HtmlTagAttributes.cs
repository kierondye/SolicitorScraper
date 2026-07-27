using System.Net;

namespace SolicitorScraper.Api.Features.Solicitors;

internal static class HtmlTagAttributes
{
    public static string Read(string tag, string name)
    {
        var marker = name + "=";

        var start = tag.IndexOf(
            marker,
            StringComparison.OrdinalIgnoreCase);

        if (start < 0)
            return "";

        start += marker.Length;

        if (start >= tag.Length ||
            tag[start] is not ('"' or '\''))
        {
            return "";
        }

        var quote = tag[start++];
        var end = tag.IndexOf(quote, start);

        return end < 0
            ? ""
            : WebUtility.HtmlDecode(tag[start..end]);
    }
}