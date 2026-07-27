namespace SolicitorScraper.Api.Features.Solicitors;

public interface IValuePatternStrategy
{
    string Read(HtmlFragment fragment);
}
