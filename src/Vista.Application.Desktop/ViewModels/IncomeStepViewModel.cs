namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The wizard's income step: the household's W-2 paychecks, the deductions that are a share of their gross pay, and
/// the deductions of a set dollar amount.
/// </summary>
internal sealed partial class IncomeStepViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="IncomeStepViewModel"/> class, with no paychecks or deductions.
    /// </summary>
    public IncomeStepViewModel()
    {
        this.Paychecks = new TrackedRows<PaycheckRowViewModel>();
        this.Deductions = new TrackedRows<DeductionRowViewModel>();
        this.FixedDeductions = new TrackedRows<FixedDeductionRowViewModel>();
        this.PayFrom = [Choices.PayFrom(null)];
        this.Paychecks.Changed += this.OnPaychecksChanged;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the paychecks.
    /// </summary>
    public TrackedRows<PaycheckRowViewModel> Paychecks { get; }

    /// <summary>
    /// Gets the deductions that are a share of gross pay.
    /// </summary>
    public TrackedRows<DeductionRowViewModel> Deductions { get; }

    /// <summary>
    /// Gets the deductions of a set dollar amount.
    /// </summary>
    public TrackedRows<FixedDeductionRowViewModel> FixedDeductions { get; }

    /// <summary>
    /// Gets the paychecks a deduction can be taken from: every paycheck, or one earner's.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<Choice<PersonName?>> PayFrom { get; private set; }

    /// <summary>
    /// Gets what keeps the step from being finished, or an empty string when nothing does.
    /// </summary>
    public string Problem =>
        this.Paychecks.Items.Select(row => row.Problem)
            .Concat(this.Deductions.Items.Select(row => row.Problem))
            .Concat(this.Deductions.Items.Select(this.TakenFromProblem))
            .Concat(this.FixedDeductions.Items.Select(row => row.Problem))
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
        this.FixedDeductions.Clear();
        foreach (Paycheck paycheck in income.Paychecks)
        {
            this.Paychecks.Add(new PaycheckRowViewModel(paycheck));
        }

        foreach (Deduction deduction in income.Deductions)
        {
            this.Deductions.Add(new DeductionRowViewModel(deduction));
        }

        foreach (FixedDeduction deduction in income.FixedDeductions)
        {
            this.FixedDeductions.Add(new FixedDeductionRowViewModel(deduction));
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
        ImmutableArray<FixedDeduction> fixedDeductions =
            [.. this.FixedDeductions.Items.Select(row => row.ToFixedDeduction()).OfType<FixedDeduction>()];
        return new Income { Paychecks = paychecks, Deductions = deductions, FixedDeductions = fixedDeductions };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets what is wrong with the paychecks a deduction is taken from: an earner no paycheck names.
    /// </summary>
    /// <param name="row">The deduction.</param>
    /// <returns>The problem; empty when there is none.</returns>
    private string TakenFromProblem(DeductionRowViewModel row)
    {
        Choice<PersonName?>? takenFrom = row.TakenFrom;
        return takenFrom is null || this.PayFrom.Contains(takenFrom)
            ? string.Empty
            : $"Choose whose pay {row.Name.Trim()} is taken from.";
    }

    /// <summary>
    /// Lists the earners again when the paychecks change, and shows each deduction's choice against the new list.
    /// </summary>
    /// <param name="sender">The paychecks.</param>
    /// <param name="e">Nothing.</param>
    private void OnPaychecksChanged(object? sender, EventArgs e)
    {
        ImmutableArray<Choice<PersonName?>> payFrom =
        [
            Choices.PayFrom(null),
            .. this.Paychecks.Items
                .Select(row => row.Earner.Trim())
                .Where(earner => earner.Length > 0)
                .Distinct(StringComparer.Ordinal)
                .Select(earner => Choices.PayFrom(new PersonName(earner))),
        ];
        if (payFrom.SequenceEqual(this.PayFrom))
        {
            return;
        }

        this.PayFrom = payFrom;
        foreach (DeductionRowViewModel row in this.Deductions.Items)
        {
            row.ShowTakenFrom();
        }
    }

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
    /// Adds a row for another deduction that is a share of gross pay.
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

    /// <summary>
    /// Adds a row for another deduction of a set dollar amount.
    /// </summary>
    [RelayCommand]
    private void AddFixedDeduction()
    {
        this.FixedDeductions.Add(new FixedDeductionRowViewModel());
    }

    /// <summary>
    /// Removes a set-amount deduction's row.
    /// </summary>
    /// <param name="row">The row.</param>
    [RelayCommand]
    private void RemoveFixedDeduction(FixedDeductionRowViewModel row)
    {
        this.FixedDeductions.Remove(row);
    }

    #endregion Private Methods
}
