namespace Vista.Application.Desktop;

using System;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Vista.Adapter.Plans.Contracts;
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
            desktop.MainWindow = OpenWindow(this.Services);
        }

        base.OnFrameworkInitializationCompleted();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Builds the window and its view model.
    /// </summary>
    /// <param name="services">The app's services.</param>
    /// <returns>The window.</returns>
    private static MainWindow OpenWindow(ServiceProvider services)
    {
        MainWindow window = new MainWindow();
        PlanServices plans = new PlanServices
        {
            Calculator = services.GetRequiredService<IBudgetCalculator>(),
            Starters = services.GetRequiredService<IStarterBudgets>(),
            Files = services.GetRequiredService<IPlanFiles>(),
            Clock = services.GetRequiredService<TimeProvider>(),
        };
        window.DataContext = new MainWindowViewModel(plans, window);
        return window;
    }

    #endregion Private Methods
}
