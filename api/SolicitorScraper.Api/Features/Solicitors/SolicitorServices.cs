using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public static class SolicitorServices
{
    public static IServiceCollection AddSolicitorServices(this IServiceCollection services)
    {
        services.AddSingleton<SolicitorsDotComParser>();
        return services;
    }
}