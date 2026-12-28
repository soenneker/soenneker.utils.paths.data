using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Utils.Paths.Data.Abstract;

namespace Soenneker.Utils.Paths.Data.Registrars;

/// <summary>
/// Resolves writable application data paths for local, Azure App Service, and Fly.io deployments.
/// </summary>
public static class DataPathUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="IDataPathUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddDataPathUtilAsSingleton(this IServiceCollection services)
    {
        services.TryAddSingleton<IDataPathUtil, DataPathUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="IDataPathUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddDataPathUtilAsScoped(this IServiceCollection services)
    {
        services.TryAddScoped<IDataPathUtil, DataPathUtil>();

        return services;
    }
}
