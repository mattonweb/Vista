namespace Vista.Application.Desktop;

using System;
using Microsoft.Extensions.DependencyInjection;
using Vista.Adapter.Plans;
using Vista.Adapter.Updates;
using Vista.Adapter.Updates.Configuration;

/// <summary>
/// Vista's composition root: registers the plans adapter, the updates adapter and the clock.
/// </summary>
internal static class Composition
{
    /// <summary>
    /// The GitHub repository whose releases hold Vista's updates, which the release workflow publishes.
    /// </summary>
    private const string ReleasesRepository = "https://github.com/mattonweb/Vista";

    #region Public Methods

    /// <summary>
    /// Registers every service the app uses.
    /// </summary>
    /// <returns>The service provider. The caller disposes it when the app exits.</returns>
    public static ServiceProvider BuildServices()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System);
        services.AddPlansAdapter();
        services.AddUpdatesAdapter(new UpdatesOptions { Repository = new Uri(ReleasesRepository) });
        return services.BuildServiceProvider();
    }

    #endregion Public Methods
}
