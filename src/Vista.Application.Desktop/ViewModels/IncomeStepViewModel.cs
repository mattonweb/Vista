namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The wizard's income step: the household's W-2 paychecks and the deductions from their gross pay.
/// </summary>
internal sealed partial class IncomeStepViewModel
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="IncomeStepViewModel"/> class, with no paychecks or deductions.
    /// </summary>
    public IncomeStepViewModel()
    {
        this.Paychecks = new TrackedRows<PaycheckRowViewModel>();
        this.Deductions = new TrackedRows<DeductionRowViewModel>();
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the paychecks.
    /// </summary>
    public TrackedRows<PaycheckRowViewModel> Paychecks { get; }

    /// <summary>
    /// Gets the deductions from gross pay.
    /// </summary>
    public TrackedRows<DeductionRowViewModel> Deductions { get; }

    /// <summary>
    /// Gets what keeps the step from being finished, or an empty string when nothing does.
    /// </summary>
    public string Problem =>
        this.Paychecks.Items.Select(row => row.Problem)
            .Concat(this.Deductions.Items.Select(row => row.Problem))
            .FirstOrDefault(problem => problem.Length > 0) ?? string.Empty;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Replaces the rows with a budget's income.
    /// </summary>
    /// <param name="income">The income.</param>
    public void Load(Income income)
    {
        ArgumentNullException.ThrowIfNull(income);
        this.Paychecks.Clear();
        this.Deductions.Clear();
        foreach (Paycheck paycheck in income.Paychecks)
        {
            this.Paychecks.Add(new PaycheckRowViewModel(paycheck));
        }

        foreach (Deduction deduction in income.Deductions)
        {
            this.Deductions.Add(new DeductionRowViewModel(deduction));
        }
    }

    /// <summary>
    /// Gets the income as the budget holds it.
    /// </summary>
    /// <returns>The income; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Income? ToIncome()
    {
        if (this.Problem.Length > 0)
        {
            return null;
        }

        ImmutableArray<Paycheck> paychecks =
            [.. this.Paychecks.Items.Select(row => row.ToPaycheck()).OfType<Paycheck>()];
        ImmutableArray<Deduction> deductions =
            [.. this.Deductions.Items.Select(row => row.ToDeduction()).OfType<Deduction>()];
        return new Income { Paychecks = paychecks, Deductions = deductions };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Adds a row for another paycheck.
    /// </summary>
    [RelayCommand]
    private void AddPaycheck()
    {
        this.Paychecks.Add(new PaycheckRowViewModel());
    }

    /// <summary>
    /// Removes a paycheck's row.
    /// </summary>
    /// <param name="row">The row.</param>
    [RelayCommand]
    private void RemovePaycheck(PaycheckRowViewModel row)
    {
        this.Paychecks.Remove(row);
    }

    /// <summary>
    /// Adds a row for another deduction.
    /// </summary>
    [RelayCommand]
    private void AddDeduction()
    {
        this.Deductions.Add(new DeductionRowViewModel());
    }

    /// <summary>
    /// Removes a deduction's row.
    /// </summary>
    /// <param name="row">The row.</param>
    [RelayCommand]
    private void RemoveDeduction(DeductionRowViewModel row)
    {
        this.Deductions.Remove(row);
    }

    #endregion Private Methods
}
