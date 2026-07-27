namespace SolicitorScraper.Api.Features.Solicitors;

public sealed class ResultItemLocator
{
    private readonly ResultPageLayout _layout;

    public ResultItemLocator(ResultPageLayout layout)
    {
        _layout = layout;
    }

    public IEnumerable<HtmlFragment> Find(string html)
    {
        var sectionStart = html.IndexOf(
            _layout.SectionStart,
            StringComparison.Ordinal);

        if (sectionStart < 0)
        {
            throw new FormatException(
                "The results section was not found.");
        }

        var sectionEnd = html.IndexOf(
            _layout.SectionEnd,
            sectionStart,
            StringComparison.Ordinal);

        if (sectionEnd < 0)
        {
            throw new FormatException(
                "The end of the results section was not found.");
        }

        var cursor = sectionStart + _layout.SectionStart.Length;

        while (cursor < sectionEnd)
        {
            var itemStart = html.IndexOf(
                _layout.ItemStart,
                cursor,
                StringComparison.Ordinal);

            if (itemStart < 0 || itemStart >= sectionEnd)
                yield break;

            var nextItem = html.IndexOf(
                _layout.ItemStart,
                itemStart + _layout.ItemStart.Length,
                StringComparison.Ordinal);

            var itemEnd =
                nextItem >= 0 && nextItem < sectionEnd
                    ? nextItem
                    : sectionEnd;

            yield return new HtmlFragment(
                html[itemStart..itemEnd]);

            cursor = itemEnd;
        }
    }
}
