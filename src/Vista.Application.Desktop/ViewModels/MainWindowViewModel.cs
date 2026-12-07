namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The window: the start page until a plan is open, the onboarding wizard while one is being made or changed, and the
/// open plan's budget. CommunityToolkit.Mvvm's source generator requires the partial class and properties.
/// </summary>
internal sealed partial class MainWindowViewModel : ObservableObject
{
    /// <summary>
    /// The plans adapter's services and the clock.
    /// </summary>
    private readonly PlanServices _services;

    /// <summary>
    /// The window's file dialogs.
    /// </summary>
    private readonly IWindowServices _window;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class, showing the start page.
    /// </summary>
    /// <param name="services">The plans adapter's services and the clock.</param>
    /// <param name="window">The window's file dialogs.</param>
    /// <param name="updates">The window's updates: the menu's check and the notice when one is ready.</param>
    public MainWindowViewModel(PlanServices services, IWindowServices window, UpdatesViewModel updates)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(updates);
        this._services = services;
        this._window = window;
        this.Updates = updates;
        this.Notice = string.Empty;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the window's updates: the menu's check and the notice when one is ready.
    /// </summary>
    public UpdatesViewModel Updates { get; }

    /// <summary>
    /// Gets the wizard while it is shown; otherwise <see langword="null"/>.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStartShown), nameof(IsWizardShown), nameof(IsBudgetShown))]
    public partial WizardViewModel? Wizard { get; private set; }

    /// <summary>
    /// Gets the open plan; <see langword="null"/> while none is open.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStartShown), nameof(IsBudgetShown), nameof(Title))]
    [NotifyCanExecuteChangedFor(nameof(EditBudgetCommand))]
    public partial BudgetViewModel? Budget { get; private set; }

    /// <summary>
    /// Gets what the notice bar says; an empty string hides it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNoticeShown))]
    public partial string Notice { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the start page shows: no plan is open and the wizard is not running.
    /// </summary>
    public bool IsStartShown => this.Wizard is null && this.Budget is null;

    /// <summary>
    /// Gets a value indicating whether the wizard shows.
    /// </summary>
    public bool IsWizardShown => this.Wizard is not null;

    /// <summary>
    /// Gets a value indicating whether the open plan's budget shows.
    /// </summary>
    public bool IsBudgetShown => this.Wizard is null && this.Budget is not null;

    /// <summary>
    /// Gets a value indicating whether the notice bar shows.
    /// </summary>
    public bool IsNoticeShown => this.Notice.Length > 0;

    /// <summary>
    /// Gets the window's title: the open plan's name, then Vista.
    /// </summary>
    public string Title => this.Budget is null ? "Vista" : this.Budget.Name + " - Vista";

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Gets what the notice bar says when a plan file cannot be opened.
    /// </summary>
    /// <param name="status">Why it could not be opened.</param>
    /// <returns>The notice.</returns>
    private static string OpenProblem(PlanOpenStatus status)
    {
        return status switch
        {
            PlanOpenStatus.Missing =>
                "That plan file is no longer there.",
            PlanOpenStatus.Unreadable =>
                "Vista could not read that file. It may be open in another program.",
            PlanOpenStatus.NewerFormat =>
                "That plan was saved by a newer version of Vista.",
            _ =>
                "That file is not a Vista plan, or it is damaged.",
        };
    }

    /// <summary>
    /// Starts the wizard for a new plan.
    /// </summary>
    [RelayCommand]
    private void CreatePlan()
    {
        this.ShowWizard(null);
    }

    /// <summary>
    /// Starts the wizard on the open plan, to change its budget.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditBudget))]
    private void EditBudget()
    {
        this.ShowWizard(this.Budget);
    }

    /// <summary>
    /// Gets whether there is an open plan to change.
    /// </summary>
    /// <returns><see langword="true"/> while a plan is open.</returns>
    private bool CanEditBudget()
    {
        return this.Budget is not null;
    }

    /// <summary>
    /// Asks which plan file to open, and shows its budget.
    /// </summary>
    /// <returns>A task that completes when the plan shows, the person cancelled, or the notice says why not.</returns>
    [RelayCommand]
    private async Task OpenPlanAsync()
    {
        PlanPath? path = await this._window.PickPlanAsync().ConfigureAwait(true);
        if (path is null)
        {
            return;
        }

        PlanOpening opening = await this._services.Files.OpenAsync(path.Value).ConfigureAwait(true);
        if (opening.Plan is null)
        {
            this.Notice = OpenProblem(opening.Status);
            return;
        }

        BudgetSummary summary = this._services.Calculator.Summarize(opening.Plan.Budget);
        this.Notice = string.Empty;
        this.Wizard = null;
        this.Budget = new BudgetViewModel(opening.Plan, path.Value, summary, this._services);
    }

    /// <summary>
    /// Hides the notice bar.
    /// </summary>
    [RelayCommand]
    private void DismissNotice()
    {
        this.Notice = string.Empty;
    }

    /// <summary>
    /// Shows the wizard.
    /// </summary>
    /// <param name="existing">The open plan, to change it; <see langword="null"/> to make a new one.</param>
    private void ShowWizard(BudgetViewModel? existing)
    {
        WizardViewModel wizard = new WizardViewModel(this._services, this._window, existing);
        wizard.Saved += this.OnWizardSaved;
        wizard.Cancelled += this.OnWizardCancelled;
        this.Notice = string.Empty;
        this.Wizard = wizard;
    }

    /// <summary>
    /// Shows the plan the wizard saved.
    /// </summary>
    /// <param name="sender">The wizard.</param>
    /// <param name="e">The saved plan.</param>
    private void OnWizardSaved(object? sender, BudgetViewModel e)
    {
        this.Budget = e;
        this.Wizard = null;
    }

    /// <summary>
    /// Goes back to what showed before the wizard: the open plan, or the start page.
    /// </summary>
    /// <param name="sender">The wizard.</param>
    /// <param name="e">Nothing.</param>
    private void OnWizardCancelled(object? sender, EventArgs e)
    {
        this.Wizard = null;
    }

    #endregion Private Methods
}
