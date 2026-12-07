namespace Vista.Application.Desktop;

using System;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Updates.Contracts;
using Vista.Application.Desktop.DTOs;
using Vista.Application.Desktop.ViewModels;
using Vista.Application.Desktop.Views;

/// <summary>
/// The Avalonia application: it builds the window and its view model from the services <see cref="Composition"/>
/// registered.
/// </summary>
internal sealed partial class App : Avalonia.Application
{
    #region Properties

    /// <summary>
    /// Gets the app's services, which <see cref="Program"/> builds and disposes; <see langword="null"/> in the XAML
    /// previewer, which shows no window.
    /// </summary>
    public ServiceProvider? Services { get; init; }

    #endregion Properties

    #region Public Methods

    /// <inheritdoc/>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <inheritdoc/>
    public override void OnFrameworkInitializationCompleted()
    {
        if (this.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && this.Services is not null)
        {
            desktop.MainWindow = OpenWindow(this.Services, desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Checks for updates a short while after the window opens, so the check never slows the start, then once a day;
    /// and has a downloaded update installed when Vista quits, starting it again if the person chose to.
    /// </summary>
    /// <param name="updates">Finds, downloads and installs updates.</param>
    /// <param name="viewModel">The window's updates.</param>
    /// <param name="desktop">The app's lifetime, which says when Vista quits.</param>
    private static void KeepUpdated(
        IAppUpdates updates,
        UpdatesViewModel viewModel,
        IClassicDesktopStyleApplicationLifetime desktop)
    {
        DispatcherTimer daily = new DispatcherTimer { Interval = TimeSpan.FromDays(1) };
        daily.Tick += (_, _) => _ = viewModel.CheckQuietlyAsync();
        _ = DispatcherTimer.RunOnce(
            () =>
            {
                _ = viewModel.CheckQuietlyAsync();
                daily.Start();
            },
            TimeSpan.FromSeconds(10));
        desktop.Exit += (_, _) => updates.InstallAtExit(viewModel.RestartsAfterQuit);
    }

    /// <summary>
    /// Builds the window and its view model, and keeps Vista updated.
    /// </summary>
    /// <param name="services">The app's services.</param>
    /// <param name="desktop">The app's lifetime, which says when Vista quits.</param>
    /// <returns>The window.</returns>
    private static MainWindow OpenWindow(ServiceProvider services, IClassicDesktopStyleApplicationLifetime desktop)
    {
        MainWindow window = new MainWindow();
        IAppUpdates updates = services.GetRequiredService<IAppUpdates>();
        UpdatesViewModel updatesViewModel = new UpdatesViewModel(updates, window.Close);
        PlanServices plans = new PlanServices
        {
            Calculator = services.GetRequiredService<IBudgetCalculator>(),
            Starters = services.GetRequiredService<IStarterBudgets>(),
            Files = services.GetRequiredService<IPlanFiles>(),
            Clock = services.GetRequiredService<TimeProvider>(),
        };
        window.DataContext = new MainWindowViewModel(plans, window, updatesViewModel);
        KeepUpdated(updates, updatesViewModel, desktop);
        return window;
    }

    #endregion Private Methods
}
