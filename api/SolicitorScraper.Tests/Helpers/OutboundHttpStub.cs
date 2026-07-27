using System.Net;
using System.Text;

/// <summary>
/// Intercepts HTTP calls and directs www.solicitors.com to local folder.
/// </summary>
public sealed class OutboundHttpStub : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri
            ?? throw new InvalidOperationException("Request URI was missing.");

        if (!uri.Host.Equals("www.solicitors.com",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Unexpected outbound HTTP request: {request.Method} {uri}");
        }

        string filename = Path.GetFileName(uri.AbsolutePath);
        string fixturePath = Path.Combine(
            AppContext.BaseDirectory,
            "solicitors.com",
            filename);

        if (!File.Exists(fixturePath))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        string html = await File.ReadAllTextAsync(
            fixturePath, cancellationToken);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(html, Encoding.UTF8, "text/html")
        };
    }
}