namespace Vista.Application.Desktop;

using System;
using Microsoft.Extensions.DependencyInjection;
using Vista.Adapter.Plans;

/// <summary>
/// Vista's composition root: registers the plans adapter and the clock.
/// </summary>
internal static class Composition
{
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
        return services.BuildServiceProvider();
    }

    #endregion Public Methods
}
