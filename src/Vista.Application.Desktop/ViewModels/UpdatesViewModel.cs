namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Updates.Contracts;

/// <summary>
/// Updates as the window shows them: the window menu's Check for updates, the checks Vista makes by itself, and the
/// notice that offers to restart into a downloaded update. An update the person does not restart for installs when
/// Vista quits. CommunityToolkit.Mvvm's source generator requires the partial class and properties.
/// </summary>
internal sealed partial class UpdatesViewModel : ObservableObject
{
    /// <summary>
    /// Finds, downloads and installs updates.
    /// </summary>
    private readonly IAppUpdates _updates;

    /// <summary>
    /// Closes the window, as its Close button does, for the restart.
    /// </summary>
    private readonly Action _close;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatesViewModel"/> class.
    /// </summary>
    /// <param name="updates">Finds, downloads and installs updates.</param>
    /// <param name="close">Closes the window, as its Close button does, for the restart.</param>
    public UpdatesViewModel(IAppUpdates updates, Action close)
    {
        ArgumentNullException.ThrowIfNull(updates);
        ArgumentNullException.ThrowIfNull(close);
        this._updates = updates;
        this._close = close;
        this.Notice = string.Empty;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets what the updates notice says; an empty string hides it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNoticeShown))]
    public partial string Notice { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the notice offers to restart into an update that is ready.
    /// </summary>
    [ObservableProperty]
    public partial bool OffersRestart { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the updates notice shows.
    /// </summary>
    public bool IsNoticeShown => this.Notice.Length > 0;

    /// <summary>
    /// Gets a value indicating whether the person chose to restart into the update, so Vista starts again once it has
    /// installed.
    /// </summary>
    public bool RestartsAfterQuit { get; private set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Checks for an update, and offers the restart when one is ready. Says nothing otherwise: Vista up to date, a copy
    /// that was not installed, and a check that failed are all quiet.
    /// </summary>
    /// <returns>A task that completes when the check has finished.</returns>
    public async Task CheckQuietlyAsync()
    {
        UpdateCheck check = await this._updates.PrepareAsync(CancellationToken.None).ConfigureAwait(true);
        if (check.Status == UpdateStatus.Ready)
        {
            this.ShowReady(check);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets what a check the person asked for found, when no update is ready.
    /// </summary>
    /// <param name="check">The check.</param>
    /// <returns>The notice.</returns>
    private static string Found(UpdateCheck check)
    {
        return check.Status switch
        {
            UpdateStatus.UpToDate =>
                $"Vista {check.Version?.Value} is the latest version.",
            UpdateStatus.NotInstalled =>
                "Only Vista installed by its installer updates itself. This copy was built or unzipped by hand.",
            _ =>
                "Vista could not check for updates. Check the connection, then try again.",
        };
    }

    /// <summary>
    /// Says an update is ready and offers the restart.
    /// </summary>
    /// <param name="check">The check that found it.</param>
    private void ShowReady(UpdateCheck check)
    {
        this.Notice = $"Vista {check.Version?.Value} is ready. It installs when you quit, or restart now.";
        this.OffersRestart = true;
    }

    /// <summary>
    /// Checks for an update because the person asked, and says what the check found.
    /// </summary>
    /// <returns>A task that completes when the notice says what the check found.</returns>
    [RelayCommand]
    private async Task CheckAsync()
    {
        this.OffersRestart = false;
        this.Notice = "Checking for updates…";
        UpdateCheck check = await this._updates.PrepareAsync(CancellationToken.None).ConfigureAwait(true);
        if (check.Status == UpdateStatus.Ready)
        {
            this.ShowReady(check);
            return;
        }

        this.Notice = Found(check);
    }

    /// <summary>
    /// Closes Vista as its Close button does, and has it start again once the update is installed.
    /// </summary>
    [RelayCommand]
    private void Restart()
    {
        this.RestartsAfterQuit = true;
        this._close();
    }

    /// <summary>
    /// Hides the updates notice. An update that is ready still installs when Vista quits.
    /// </summary>
    [RelayCommand]
    private void Dismiss()
    {
        this.Notice = string.Empty;
        this.OffersRestart = false;
    }

    #endregion Private Methods
}
