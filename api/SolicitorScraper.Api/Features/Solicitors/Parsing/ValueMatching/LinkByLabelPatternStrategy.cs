namespace SolicitorScraper.Api.Features.Solicitors;

public sealed record LinkByLabelPatternStrategy(
    string Label) : IValuePatternStrategy
{
    public string Read(HtmlFragment fragment)
    {
        var source = fragment.Value;
        var searchFrom = 0;

        while (searchFrom < source.Length)
        {
            var labelStart = source.IndexOf(
                Label,
                searchFrom,
                StringComparison.OrdinalIgnoreCase);

            if (labelStart < 0)
                return "";

            var labelEnd = labelStart + Label.Length;

            var closingAnchor = source.IndexOf(
                "</a>",
                labelEnd,
                StringComparison.OrdinalIgnoreCase);

            // Ensure this is visible text immediately before </a>,
            // rather than the label occurring in an attribute.
            if (closingAnchor >= 0 &&
                string.IsNullOrWhiteSpace(
                    source[labelEnd..closingAnchor]))
            {
                var openingAnchor = source.LastIndexOf(
                    "<a",
                    labelStart,
                    StringComparison.OrdinalIgnoreCase);

                if (openingAnchor < 0)
                    return "";

                var openingTagEnd = source.IndexOf(
                    '>',
                    openingAnchor);

                if (openingTagEnd < 0 ||
                    openingTagEnd > labelStart)
                {
                    return "";
                }

                var openingTag =
                    source[openingAnchor..(openingTagEnd + 1)];

                return HtmlTagAttributes.Read(
                    openingTag,
                    "href");
            }

            searchFrom = labelEnd;
        }

        return "";
    }
}
