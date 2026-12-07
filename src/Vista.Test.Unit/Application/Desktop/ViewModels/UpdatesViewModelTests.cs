namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Updates.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying how the <see cref="UpdatesViewModel"/> class shows what a check for updates
/// found, through fake updates that never go online.
/// </summary>
[TestClass]
public sealed class UpdatesViewModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a check Vista makes by itself offers the restart when an update is ready.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task CheckQuietlyAsync_UpdateReady_OffersRestart()
    {
        // Arrange (Given)
        UpdatesViewModel updates = new UpdatesViewModel(Finding(UpdateStatus.Ready, "2026.1210.1"), () => { });

        // Act (When)
        await updates.CheckQuietlyAsync();

        // Assert (Then)
        Assert.AreEqual(
            "Vista 2026.1210.1 is ready. It installs when you quit, or restart now.",
            updates.Notice,
            "The notice should name the update and say when it installs.");
        Assert.IsTrue(
            updates.OffersRestart,
            "The notice should offer the restart.");
    }

    /// <summary>
    /// Unit test to verify that a check Vista makes by itself says nothing when Vista is up to date.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task CheckQuietlyAsync_UpToDate_SaysNothing()
    {
        // Arrange (Given)
        UpdatesViewModel updates = new UpdatesViewModel(Finding(UpdateStatus.UpToDate, "2026.1206.1"), () => { });

        // Act (When)
        await updates.CheckQuietlyAsync();

        // Assert (Then)
        Assert.IsFalse(
            updates.IsNoticeShown,
            "A check Vista makes by itself should be quiet when there is nothing to install.");
    }

    /// <summary>
    /// Unit test to verify that a check the person asks for says what it found, even when there is no update.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Check_NotInstalled_SaysOnlyInstalledCopiesUpdate()
    {
        // Arrange (Given)
        UpdatesViewModel updates = new UpdatesViewModel(Finding(UpdateStatus.NotInstalled, null), () => { });

        // Act (When)
        await updates.CheckCommand.ExecuteAsync(null);

        // Assert (Then)
        Assert.AreEqual(
            "Only Vista installed by its installer updates itself. This copy was built or unzipped by hand.",
            updates.Notice,
            "A copy that was not installed should say why it cannot update.");
        Assert.IsFalse(
            updates.OffersRestart,
            "With no update ready, there should be no restart to offer.");
    }

    /// <summary>
    /// Unit test to verify that Restart to update closes the window and has Vista start again after installing.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Restart_UpdateReady_ClosesAndRestartsAfterQuit()
    {
        // Arrange (Given)
        int closes = 0;
        UpdatesViewModel updates = new UpdatesViewModel(Finding(UpdateStatus.Ready, "2026.1210.1"), () => closes++);
        await updates.CheckQuietlyAsync();

        // Act (When)
        updates.RestartCommand.Execute(null);

        // Assert (Then)
        Assert.AreEqual(
            1,
            closes,
            "Restart to update should close the window once.");
        Assert.IsTrue(
            updates.RestartsAfterQuit,
            "Vista should start again once the update is installed.");
    }

    /// <summary>
    /// Unit test to verify that Dismiss hides the notice.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Dismiss_UpdateReady_HidesNotice()
    {
        // Arrange (Given)
        UpdatesViewModel updates = new UpdatesViewModel(Finding(UpdateStatus.Ready, "2026.1210.1"), () => { });
        await updates.CheckQuietlyAsync();

        // Act (When)
        updates.DismissCommand.Execute(null);

        // Assert (Then)
        Assert.IsFalse(
            updates.IsNoticeShown,
            "Dismiss should hide the notice.");
        Assert.IsFalse(
            updates.RestartsAfterQuit,
            "Dismissing should not ask for a restart.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets fake updates whose every check finds the same thing.
    /// </summary>
    /// <param name="status">What each check finds.</param>
    /// <param name="version">The version each check names; <see langword="null"/> for none.</param>
    /// <returns>The fake updates.</returns>
    private static FakeUpdates Finding(UpdateStatus status, string? version)
    {
        return new FakeUpdates(new UpdateCheck
        {
            Status = status,
            Version = version is null ? null : new ReleaseVersion(version),
        });
    }

    #endregion Private Methods

    /// <summary>
    /// Updates whose every check finds the same thing, and which never go online.
    /// </summary>
    private sealed class FakeUpdates : IAppUpdates
    {
        /// <summary>
        /// What each check finds.
        /// </summary>
        private readonly UpdateCheck _check;

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeUpdates"/> class.
        /// </summary>
        /// <param name="check">What each check finds.</param>
        public FakeUpdates(UpdateCheck check)
        {
            this._check = check;
        }

        /// <inheritdoc/>
        public Task<UpdateCheck> PrepareAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(this._check);
        }

        /// <inheritdoc/>
        public void InstallAtExit(bool restart)
        {
            // Nothing to install: the fake never downloads.
        }
    }
}
