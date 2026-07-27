namespace SolicitorScraper.Api.Features.Solicitors;

public sealed class ResultItemParser
{
    private readonly ResultItemSchema _schema;

    public ResultItemParser(
        ResultItemSchema schema)
    {
        _schema = schema;
    }

    public ParsedResultItem Parse(HtmlFragment item) =>
        new(
            _schema.Name.Read(item),
            _schema.Address.Read(item),
            _schema.PhoneNumber.Read(item),
            _schema.WebsiteUrl.Read(item),
            _schema.Email.Read(item),
            _schema.Description.Read(item),
            _schema.MoreInfoUrl.Read(item),
            _schema.QualityMarks.Read(item));
}
