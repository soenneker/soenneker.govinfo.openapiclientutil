using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.GovInfo.HttpClients.Registrars;
using Soenneker.GovInfo.OpenApiClientUtil.Abstract;

namespace Soenneker.GovInfo.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class GovInfoOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="GovInfoOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddGovInfoOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddGovInfoOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IGovInfoOpenApiClientUtil, GovInfoOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="GovInfoOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddGovInfoOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddGovInfoOpenApiHttpClientAsSingleton()
                .TryAddScoped<IGovInfoOpenApiClientUtil, GovInfoOpenApiClientUtil>();

        return services;
    }
}
