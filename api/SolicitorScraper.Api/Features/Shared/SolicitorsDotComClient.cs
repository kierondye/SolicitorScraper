using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Options;

namespace SolicitorScraper.Api.Features.Shared;

public static class SolicitorsDotComClientRegistration
{
    public static IServiceCollection AddSolicitorsDotComClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SolicitorsDotComOptions>()
            .BindConfiguration(SolicitorsDotComOptions.ConfigurationSectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient<SolicitorsDotComClient>((services, client) =>
        {
            SolicitorsDotComOptions value 
                = services.GetRequiredService<IOptions<SolicitorsDotComOptions>>().Value;
            client.BaseAddress = new Uri(value.BaseUrl);
        })
        .AddExtendedHttpClientLogging(options =>
        {
            // binding to the options supports DataClassificationTypeConverter
            // this is required for deserializing some of the property types
            // passing configuration directly to AddExtendedHttpClientLogging does not support all properties
            configuration
                .GetSection(SolicitorsDotComOptions.HttpClientLoggingConfigurationSectionName)
                .Bind(options);
        });

        // redaction is required for httpclient logging
        services.AddRedaction();

        return services;
    }
}

public class SolicitorsDotComClient(HttpClient solicitorsDotComClient)
{
    public async Task<LocationValidationResult> ValidateLocationNameAsync(string locationName)
    {
        string cleanLocationName = CleanLocationNameForSolicitorsDotCom(locationName);
        using HttpResponseMessage response = await GetResponseFromSolicitorsDotCom(HttpMethod.Head, cleanLocationName);
        return new LocationValidationResult(response.IsSuccessStatusCode);
    }

    public async Task<string> GetSolicitorsHtmlAsync(string locationName)
    {
        string cleanLocationName = CleanLocationNameForSolicitorsDotCom(locationName);
        using HttpResponseMessage response = await GetResponseFromSolicitorsDotCom(HttpMethod.Get, cleanLocationName);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private async Task<HttpResponseMessage> GetResponseFromSolicitorsDotCom(HttpMethod httpMethod, string cleanLocationName)
    {
        using HttpRequestMessage request = new(httpMethod, $"/conveyancing+{cleanLocationName}.html");
        request.Headers.Add("User-Agent", "Unknown/1.0");
        var response = await solicitorsDotComClient.SendAsync(request);
        return response;
    }

    private static string CleanLocationNameForSolicitorsDotCom(string locationName)
    {
        // url encode because this will be in a url
        // trim because the url will not expect whitespace
        // replace space with hyphen because that is the solicitors.com pattern
        // lowercase because other casing causes solicitors.com to redirect rather than return page directly
        return UrlEncoder.Default.Encode(locationName.Trim().Replace(" ", "-").ToLowerInvariant());
    }
}

public record LocationValidationResult(bool IsValid);

public class SolicitorsDotComOptions
{
    public const string ConfigurationSectionName = "SolicitorsDotCom";
    public const string HttpClientLoggingConfigurationSectionName = ConfigurationSectionName + ":HttpClientLogging";

    [Url]
    public string BaseUrl { get; set; } = "https://www.solicitors.com";
}