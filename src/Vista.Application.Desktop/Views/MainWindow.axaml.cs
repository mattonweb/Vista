namespace Vista.Application.Desktop.Views;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// The main window: the title row with the menu and the window's buttons, the notice bar, and the page below them. It
/// provides the file dialogs its view model asks for.
/// </summary>
internal sealed partial class MainWindow : Window, IWindowServices
{
    /// <summary>
    /// The most of the screen's working area the window takes when it first opens, so its title row and edges stay
    /// on screen where they can be dragged.
    /// </summary>
    private const double ScreenShare = 0.9;

    /// <summary>
    /// The maximize button's glyph in Segoe Fluent Icons and Segoe MDL2 Assets.
    /// </summary>
    private const string MaximizeSymbol = "";

    /// <summary>
    /// The glyph the maximize button shows while the window is maximized.
    /// </summary>
    private const string RestoreSymbol = "";

    /// <summary>
    /// The extension a plan file's name ends in, without its dot.
    /// </summary>
    private const string PlanExtension = "vista";

    /// <summary>
    /// The files the Open and Save dialogs offer: Vista plans.
    /// </summary>
    private static readonly FilePickerFileType PlanFiles = new FilePickerFileType("Vista plan")
    {
        Patterns = ["*." + PlanExtension],
    };

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow()
    {
        this.InitializeComponent();
        this.FitToScreen();
    }

    #endregion Constructors

    #region Public Methods

    /// <inheritdoc/>
    public async Task<PlanPath?> PickPlanAsync()
    {
        FilePickerOpenOptions options = new FilePickerOpenOptions
        {
            Title = "Open plan",
            AllowMultiple = false,
            FileTypeFilter = [PlanFiles, FilePickerFileTypes.All],
        };
        IReadOnlyList<IStorageFile> files = await this.StorageProvider
            .OpenFilePickerAsync(options)
            .ConfigureAwait(true);
        string? path = files.Count == 0 ? null : files[0].TryGetLocalPath();
        return path is null ? null : new PlanPath(path);
    }

    /// <inheritdoc/>
    public async Task<PlanPath?> PickSaveTargetAsync(string suggestedName)
    {
        FilePickerSaveOptions options = new FilePickerSaveOptions
        {
            Title = "Save plan",
            SuggestedFileName = suggestedName,
            DefaultExtension = PlanExtension,
            FileTypeChoices = [PlanFiles],
            ShowOverwritePrompt = true,
        };
        IStorageFile? file = await this.StorageProvider.SaveFilePickerAsync(options).ConfigureAwait(true);
        string? path = file?.TryGetLocalPath();
        return path is null ? null : new PlanPath(path);
    }

    #endregion Public Methods

    #region Protected Methods

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != WindowStateProperty)
        {
            return;
        }

        this.ShowMaximizeOrRestore();
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Shrinks the window's starting size to fit the screen it opens on. The size in the markup suits a large
    /// screen; on a small or highly scaled one it would put the title row and the bottom edge off screen.
    /// </summary>
    private void FitToScreen()
    {
        Screen? screen = this.Screens.ScreenFromWindow(this) ?? this.Screens.Primary;
        if (screen is null)
        {
            return;
        }

        PixelRect workingArea = screen.WorkingArea;
        this.Width = Math.Min(this.Width, workingArea.Width / screen.Scaling * ScreenShare);
        this.Height = Math.Min(this.Height, workingArea.Height / screen.Scaling * ScreenShare);
    }

    /// <summary>
    /// Minimizes the window when its minimize button is clicked.
    /// </summary>
    /// <param name="sender">The minimize button.</param>
    /// <param name="e">The click.</param>
    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// Maximizes the window when its maximize button is clicked, or restores it when it is already maximized.
    /// </summary>
    /// <param name="sender">The maximize button.</param>
    /// <param name="e">The click.</param>
    private void OnMaximizeClick(object? sender, RoutedEventArgs e)
    {
        this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    /// <summary>
    /// Closes the window, and with it the app, when its close button is clicked.
    /// </summary>
    /// <param name="sender">The close button.</param>
    /// <param name="e">The click.</param>
    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }

    /// <summary>
    /// Shows the maximize button as Restore while the window is maximized, as a standard title bar does.
    /// </summary>
    private void ShowMaximizeOrRestore()
    {
        bool maximized = this.WindowState == WindowState.Maximized;
        this.MaximizeGlyph.Text = maximized ? RestoreSymbol : MaximizeSymbol;
        AutomationProperties.SetName(this.MaximizeButton, maximized ? "Restore" : "Maximize");
    }

    #endregion Private Methods
}
