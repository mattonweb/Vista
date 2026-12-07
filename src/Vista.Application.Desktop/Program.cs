namespace Vista.Application.Desktop;

using System;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Velopack;

/// <summary>
/// Starts Vista.
/// </summary>
internal static class Program
{
    #region Public Methods

    /// <summary>
    /// Builds the app's services and starts Avalonia with the classic desktop lifetime. Run by the installer with a
    /// hook's arguments, it lets Velopack carry out the hook and end the process first: Velopack asks to run before any
    /// other code. Vista needs no hooks of its own, and an update is never applied at startup, only when Vista quits.
    /// </summary>
    /// <param name="args">The command-line arguments, which Vista does not use yet.</param>
    /// <returns>The exit code.</returns>
    [STAThread]
    public static int Main(string[] args)
    {
        VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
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
