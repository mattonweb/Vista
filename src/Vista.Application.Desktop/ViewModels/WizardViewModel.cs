namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The onboarding wizard: a step at a time, who the plan is for, the paychecks, the rent, and the expenses, then a
/// review and Finish, which saves the plan file. A new plan's budget starts from typical US figures once the household
/// is entered; an existing plan's budget starts from what it holds. CommunityToolkit.Mvvm's source generator requires
/// the partial class and properties.
/// </summary>
internal sealed partial class WizardViewModel : ObservableObject
{
    /// <summary>
    /// The file name a new plan's Save dialog suggests.
    /// </summary>
    private const string SuggestedName = "My plan";

    /// <summary>
    /// The plans adapter's services and the clock.
    /// </summary>
    private readonly PlanServices _services;

    /// <summary>
    /// The window's file dialogs.
    /// </summary>
    private readonly IWindowServices _window;

    /// <summary>
    /// Where the plan is saved and the month its budget starts.
    /// </summary>
    private readonly WizardOrigin _origin;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="WizardViewModel"/> class.
    /// </summary>
    /// <param name="services">The plans adapter's services and the clock.</param>
    /// <param name="window">The window's file dialogs.</param>
    /// <param name="existing">The open plan, to change it; <see langword="null"/> to make a new one.</param>
    public WizardViewModel(PlanServices services, IWindowServices window, BudgetViewModel? existing)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(window);
        this._services = services;
        this._window = window;
        this._origin = new WizardOrigin
        {
            Location = existing?.Location,
            Starts = existing?.Plan.Budget.Starts ?? ThisMonth(services.Clock),
        };
        this.Step = WizardStep.Household;
        this.Problem = string.Empty;
        this.Household.People.Changed += this.OnFormChanged;
        this.Income.Paychecks.Changed += this.OnFormChanged;
        this.Income.Deductions.Changed += this.OnFormChanged;
        this.Income.FixedDeductions.Changed += this.OnFormChanged;
        this.Housing.PropertyChanged += this.OnHousingChanged;
        this.FixedExpenses.Expenses.Changed += this.OnFormChanged;
        this.VariableExpenses.Expenses.Changed += this.OnFormChanged;
        if (existing is not null)
        {
            this.Household.Load(existing.Plan.Household);
            this.LoadBudget(existing.Plan.Budget);
        }

        this.Refresh();
    }

    #endregion Constructors

    #region Events

    /// <summary>
    /// Occurs when the plan has been saved: the wizard is finished.
    /// </summary>
    public event EventHandler<BudgetViewModel>? Saved;

    /// <summary>
    /// Occurs when the person cancels the wizard.
    /// </summary>
    public event EventHandler? Cancelled;

    #endregion Events

    #region Properties

    /// <summary>
    /// Gets the household step.
    /// </summary>
    public HouseholdStepViewModel Household { get; } = new HouseholdStepViewModel();

    /// <summary>
    /// Gets the income step.
    /// </summary>
    public IncomeStepViewModel Income { get; } = new IncomeStepViewModel();

    /// <summary>
    /// Gets the housing step.
    /// </summary>
    public HousingStepViewModel Housing { get; } = new HousingStepViewModel();

    /// <summary>
    /// Gets the fixed expenses step.
    /// </summary>
    public ExpenseListViewModel FixedExpenses { get; } = new ExpenseListViewModel(Necessity.Need);

    /// <summary>
    /// Gets the variable expenses step.
    /// </summary>
    public ExpenseListViewModel VariableExpenses { get; } = new ExpenseListViewModel(Necessity.Want);

    /// <summary>
    /// Gets the step shown.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Page))]
    [NotifyCanExecuteChangedFor(nameof(BackCommand), nameof(NextCommand), nameof(FinishCommand))]
    public partial WizardStep Step { get; private set; }

    /// <summary>
    /// Gets the step's title, introduction and position, and which step's form shows.
    /// </summary>
    public WizardPage Page => WizardPages.For(this.Step);

    /// <summary>
    /// Gets what keeps the step shown from being finished, or why the plan could not be saved; an empty string when
    /// nothing does.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand), nameof(FinishCommand))]
    public partial string Problem { get; private set; }

    /// <summary>
    /// Gets the summary of the budget as the wizard holds it; <see langword="null"/> until there is a budget whose
    /// every step is complete.
    /// </summary>
    [ObservableProperty]
    public partial SummaryViewModel? Summary { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the budget's steps hold a budget yet: a new plan's budget starts once the
    /// household is entered.
    /// </summary>
    public bool HasBudget { get; private set; }

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Gets the month it is now, by the computer's clock and time zone.
    /// </summary>
    /// <param name="clock">The clock.</param>
    /// <returns>The month.</returns>
    private static BudgetMonth ThisMonth(TimeProvider clock)
    {
        DateTimeOffset now = clock.GetLocalNow();
        return new BudgetMonth(now.Year, now.Month);
    }

    /// <summary>
    /// Goes back a step.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        this.Step = this.Step - 1;
        this.Refresh();
    }

    /// <summary>
    /// Gets whether there is a step to go back to.
    /// </summary>
    /// <returns><see langword="true"/> after the first step.</returns>
    private bool CanGoBack()
    {
        return this.Step > WizardStep.Household;
    }

    /// <summary>
    /// Goes on to the next step. Leaving the household step for the first time starts a new plan's budget from
    /// typical US figures.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanGoOn))]
    private void Next()
    {
        Household? household = this.Household.ToHousehold();
        if (!this.HasBudget && household is not null)
        {
            this.LoadBudget(this._services.Starters.ForRenter(household, this._origin.Starts));
        }

        this.Step = this.Step + 1;
        this.Refresh();
    }

    /// <summary>
    /// Gets whether the step shown is finished and is not the last.
    /// </summary>
    /// <returns><see langword="true"/> when the person can go on.</returns>
    private bool CanGoOn()
    {
        return this.Step < WizardStep.Review && this.Problem.Length == 0;
    }

    /// <summary>
    /// Saves the plan: over its own file when it has one, or where the person chooses.
    /// </summary>
    /// <returns>A task that completes when the plan is saved, or the person cancelled, or the problem says why not.</returns>
    [RelayCommand(CanExecute = nameof(CanFinish))]
    private async Task FinishAsync()
    {
        Plan? plan = this.ToPlan();
        if (plan is null)
        {
            return;
        }

        PlanPath? location = this._origin.Location ?? await this._window.PickSaveTargetAsync(SuggestedName)
            .ConfigureAwait(true);
        if (location is null)
        {
            return;
        }

        PlanSaveStatus status = await this._services.Files.SaveAsync(location.Value, plan).ConfigureAwait(true);
        if (status != PlanSaveStatus.Saved)
        {
            this.Problem = $"Vista could not save the plan to {location.Value.Value}. Choose Finish to try again.";
            return;
        }

        BudgetSummary summary = this._services.Calculator.Summarize(plan.Budget);
        this.Saved?.Invoke(this, new BudgetViewModel(plan, location.Value, summary, this._services));
    }

    /// <summary>
    /// Gets whether the wizard is on its last step with a complete plan.
    /// </summary>
    /// <returns><see langword="true"/> when the plan can be saved.</returns>
    private bool CanFinish()
    {
        return this.Step == WizardStep.Review && this.Summary is not null;
    }

    /// <summary>
    /// Leaves the wizard without saving.
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        this.Cancelled?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Shows a budget in the budget's steps.
    /// </summary>
    /// <param name="budget">The budget.</param>
    private void LoadBudget(Budget budget)
    {
        this.Income.Load(budget.Income);
        this.Housing.Load(budget.Housing);
        this.FixedExpenses.Load(budget.FixedExpenses);
        this.VariableExpenses.Load(budget.VariableExpenses);
        this.HasBudget = true;
    }

    /// <summary>
    /// Gets the plan as the wizard holds it.
    /// </summary>
    /// <returns>The plan; <see langword="null"/> while a step is incomplete.</returns>
    private Plan? ToPlan()
    {
        Household? household = this.Household.ToHousehold();
        Budget? budget = this.ToBudget();
        if (household is null || budget is null)
        {
            return null;
        }

        return new Plan { Household = household, Budget = budget };
    }

    /// <summary>
    /// Gets the budget as the wizard holds it.
    /// </summary>
    /// <returns>The budget; <see langword="null"/> while there is none or one of its steps is incomplete.</returns>
    private Budget? ToBudget()
    {
        Income? income = this.Income.ToIncome();
        Housing? housing = this.Housing.ToHousing();
        ImmutableArray<BudgetLine>? fixedExpenses = this.FixedExpenses.ToLines();
        ImmutableArray<BudgetLine>? variableExpenses = this.VariableExpenses.ToLines();
        if (!this.HasBudget || income is null || housing is null || fixedExpenses is null || variableExpenses is null)
        {
            return null;
        }

        return new Budget
        {
            Starts = this._origin.Starts,
            Income = income,
            Housing = housing,
            FixedExpenses = fixedExpenses.Value,
            VariableExpenses = variableExpenses.Value,
        };
    }

    /// <summary>
    /// Gets what keeps the step shown from being finished.
    /// </summary>
    /// <returns>The problem, or an empty string.</returns>
    private string StepProblem()
    {
        return this.Step switch
        {
            WizardStep.Household =>
                this.Household.Problem,
            WizardStep.Income =>
                this.Income.Problem,
            WizardStep.Housing =>
                this.Housing.Problem,
            WizardStep.FixedExpenses =>
                this.FixedExpenses.Problem,
            WizardStep.VariableExpenses =>
                this.VariableExpenses.Problem,
            _ =>
                string.Empty,
        };
    }

    /// <summary>
    /// Shows the step's problem and the budget's summary as the wizard now holds them.
    /// </summary>
    private void Refresh()
    {
        this.Problem = this.StepProblem();
        Budget? budget = this.ToBudget();
        if (budget is not null)
        {
            this.Summary = new SummaryViewModel(this._services.Calculator.Summarize(budget), null);
        }

        this.FinishCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Refreshes the wizard when a row is added, removed or edited.
    /// </summary>
    /// <param name="sender">The rows.</param>
    /// <param name="e">Nothing.</param>
    private void OnFormChanged(object? sender, EventArgs e)
    {
        this.Refresh();
    }

    /// <summary>
    /// Refreshes the wizard when the housing step's answers change.
    /// </summary>
    /// <param name="sender">The housing step.</param>
    /// <param name="e">Which answer.</param>
    private void OnHousingChanged(object? sender, PropertyChangedEventArgs e)
    {
        this.Refresh();
    }

    #endregion Private Methods
}
