namespace Vista.Adapter.Updates;

using System;
using Vista.Adapter.Updates.Configuration;
using Vista.Adapter.Updates.Contracts;
using Vista.Adapter.Updates.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

/// <summary>
/// Registers the updates adapter with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IAppUpdates"/> as a singleton.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="options">The repository whose releases hold the updates.</param>
    /// <returns>The same service collection, so registrations can continue.</returns>
    public static IServiceCollection AddUpdatesAdapter(this IServiceCollection services, UpdatesOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        services.AddSingleton(options);
        services.TryAddSingleton<IUpdateFeed, VelopackFeed>();
        services.AddSingleton<IAppUpdates, AppUpdates>();
        return services;
    }
}
