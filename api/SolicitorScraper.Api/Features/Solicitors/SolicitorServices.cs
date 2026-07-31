using Microsoft.Extensions.DependencyInjection.Extensions;
using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public static class SolicitorServices
{
    public static IServiceCollection AddSolicitorServices(this IServiceCollection services)
    {
        services.AddSingleton<SolicitorsDotComParser>();
        services.AddSingleton<SolicitorSnapshotReconciler>();
        services.AddSingleton<InMemorySolicitorSnapshotRepository>();
        services.TryAddSingleton(TimeProvider.System);
        return services;
    }
}