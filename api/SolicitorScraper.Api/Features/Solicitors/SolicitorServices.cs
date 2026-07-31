using Microsoft.Extensions.DependencyInjection.Extensions;
using SolicitorScraper.Api.Features.Shared;

namespace SolicitorScraper.Api.Features.Solicitors;

public static class SolicitorServices
{
    public static IServiceCollection AddSolicitorServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<SolicitorSnapshotOptions>()
            .Bind(configuration.GetSection(
                SolicitorSnapshotOptions.ConfigurationSectionName));
        services.AddSingleton<SolicitorsDotComParser>();
        services.AddSingleton<SolicitorSnapshotReconciler>();
        services.AddSingleton<InMemorySolicitorSnapshotRepository>();
        services.AddSingleton<SolicitorSnapshotSeedDateGenerator>();
        services.AddSingleton<SolicitorSnapshotSeedFileReader>();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton(Random.Shared);
        services.AddHostedService<SolicitorSnapshotSeeder>();
        return services;
    }
}