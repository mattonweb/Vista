namespace Vista.Application.Desktop;

using System;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Starts Vista.
/// </summary>
internal static class Program
{
    #region Public Methods

    /// <summary>
    /// Builds the app's services and starts Avalonia with the classic desktop lifetime.
    /// </summary>
    /// <param name="args">The command-line arguments, which Vista does not use yet.</param>
    /// <returns>The exit code.</returns>
    [STAThread]
    public static int Main(string[] args)
    {
        using (ServiceProvider services = Composition.BuildServices())
        {
            return AppBuilder
                .Configure(() => new App { Services = services })
                .UsePlatformDetect()
                .StartWithClassicDesktopLifetime(args);
        }
    }

    /// <summary>
    /// Configures Avalonia with no services, for the XAML previewer, which calls this method by name.
    /// </summary>
    /// <returns>The configured builder.</returns>
    public static AppBuilder BuildAvaloniaApp()
    {
        AppBuilder builder = AppBuilder.Configure<App>();
        return builder.UsePlatformDetect();
    }

    #endregion Public Methods
}
