using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.UsaSpending.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.UsaSpending.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class UsaSpendingOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="UsaSpendingOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddUsaSpendingOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IUsaSpendingOpenApiHttpClient, UsaSpendingOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="UsaSpendingOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddUsaSpendingOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IUsaSpendingOpenApiHttpClient, UsaSpendingOpenApiHttpClient>();

        return services;
    }
}
