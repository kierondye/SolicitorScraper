using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Locations;

public static class LocationServices
{
    public static IServiceCollection AddLocationServices(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryLocationRepository>();
        return services;
    }
}
