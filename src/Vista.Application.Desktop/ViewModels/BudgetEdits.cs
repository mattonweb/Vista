namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// Changes one line of a budget at a time, as the budget page's editor asks: the row of fields that edits a line, and
/// the budget with that line changed, added or removed. A budget is never changed in place; each change gives a new
/// one.
/// </summary>
internal static class BudgetEdits
{
    #region Public Methods

    /// <summary>
    /// Gets the row of fields that edits a line, filled in from the budget.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="line">The line.</param>
    /// <returns>The row.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The line's kind is not one Vista knows.</exception>
    public static ObservableObject RowFor(Budget budget, LineRef line)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(line);
        Income income = budget.Income;
        return line.Kind switch
        {
            LineKind.Paycheck =>
                new PaycheckRowViewModel(income.Paychecks[line.Index]),
            LineKind.Deduction =>
                new DeductionRowViewModel(income.Deductions[line.Index]),
            LineKind.FixedDeduction =>
                new FixedDeductionRowViewModel(income.FixedDeductions[line.Index]),
            LineKind.Housing =>
                new ExpenseRowViewModel(budget.Housing.Payment) { IsHousing = true },
            LineKind.FixedExpense =>
                new ExpenseRowViewModel(budget.FixedExpenses[line.Index]),
            LineKind.VariableExpense =>
                new ExpenseRowViewModel(budget.VariableExpenses[line.Index]),
            _ =>
                throw new ArgumentOutOfRangeException(nameof(line), line.Kind, "The kind of line is not known."),
        };
    }

    /// <summary>
    /// Gets an empty row of fields for a new line.
    /// </summary>
    /// <param name="kind">The kind of line.</param>
    /// <returns>The row.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind cannot be added: a budget has exactly one rent.</exception>
    public static ObservableObject NewRow(LineKind kind)
    {
        return kind switch
        {
            LineKind.Paycheck =>
                new PaycheckRowViewModel(),
            LineKind.Deduction =>
                new DeductionRowViewModel(),
            LineKind.FixedDeduction =>
                new FixedDeductionRowViewModel(),
            LineKind.FixedExpense =>
                new ExpenseRowViewModel(Necessity.Need),
            LineKind.VariableExpense =>
                new ExpenseRowViewModel(Necessity.Want),
            _ =>
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "That kind of line cannot be added."),
        };
    }

    /// <summary>
    /// Gets the budget with a line changed, or added at the end of its list. Renaming the only paycheck of an earner
    /// carries the new name to the deductions taken from that earner's pay.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="kind">The line's kind.</param>
    /// <param name="line">The line changed; <see langword="null"/> to add one.</param>
    /// <param name="row">The row of fields with the line's new values.</param>
    /// <returns>The changed budget; <see langword="null"/> when the row is not complete.</returns>
    public static Budget? Apply(Budget budget, LineKind kind, LineRef? line, ObservableObject row)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return row switch
        {
            PaycheckRowViewModel paycheck when paycheck.ToPaycheck() is Paycheck value =>
                WithIncome(budget, WithPaycheck(budget.Income, line, value)),
            DeductionRowViewModel deduction when deduction.ToDeduction() is Deduction value =>
                WithIncome(budget, WithDeductions(budget.Income, Put(budget.Income.Deductions, line, value), budget.Income.FixedDeductions)),
            FixedDeductionRowViewModel deduction when deduction.ToFixedDeduction() is FixedDeduction value =>
                WithIncome(budget, WithDeductions(budget.Income, budget.Income.Deductions, Put(budget.Income.FixedDeductions, line, value))),
            ExpenseRowViewModel expense when expense.ToLine() is BudgetLine value =>
                WithExpense(budget, kind, line, value),
            _ =>
                null,
        };
    }

    /// <summary>
    /// Gets why a line cannot be removed: the rent, which a budget always has, or an earner's last paycheck while a
    /// deduction is still taken from that earner's pay.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="line">The line.</param>
    /// <returns>The reason; empty when the line can be removed.</returns>
    public static string RemoveProblem(Budget budget, LineRef line)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(line);
        if (line.Kind == LineKind.Housing)
        {
            return "A budget always has its rent; set it to 0 if there is none.";
        }

        if (line.Kind != LineKind.Paycheck)
        {
            return string.Empty;
        }

        Income income = budget.Income;
        PersonName earner = income.Paychecks[line.Index].Earner;
        Deduction? taken = income.Deductions.FirstOrDefault(deduction => deduction.Earner == earner);
        bool isLast = income.Paychecks.Count(paycheck => paycheck.Earner == earner) == 1;
        return isLast && taken is not null
            ? $"{taken.Name.Value} is taken from {earner.Value}'s pay. Change it to All pay or remove it first."
            : string.Empty;
    }

    /// <summary>
    /// Gets the budget without a line.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="line">The line; never the rent.</param>
    /// <returns>The changed budget.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The line is the rent, which a budget always has.</exception>
    public static Budget Remove(Budget budget, LineRef line)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(line);
        Income income = budget.Income;
        return line.Kind switch
        {
            LineKind.Paycheck =>
                WithIncome(budget, new Income
                {
                    Paychecks = income.Paychecks.RemoveAt(line.Index),
                    Deductions = income.Deductions,
                    FixedDeductions = income.FixedDeductions,
                }),
            LineKind.Deduction =>
                WithIncome(budget, WithDeductions(income, income.Deductions.RemoveAt(line.Index), income.FixedDeductions)),
            LineKind.FixedDeduction =>
                WithIncome(budget, WithDeductions(income, income.Deductions, income.FixedDeductions.RemoveAt(line.Index))),
            LineKind.FixedExpense =>
                WithExpenses(budget, budget.Housing, budget.FixedExpenses.RemoveAt(line.Index), budget.VariableExpenses),
            LineKind.VariableExpense =>
                WithExpenses(budget, budget.Housing, budget.FixedExpenses, budget.VariableExpenses.RemoveAt(line.Index)),
            _ =>
                throw new ArgumentOutOfRangeException(nameof(line), line.Kind, "That line cannot be removed."),
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets a list with an item changed, or added at the end.
    /// </summary>
    /// <typeparam name="T">The kind of item.</typeparam>
    /// <param name="items">The list.</param>
    /// <param name="line">The item changed; <see langword="null"/> to add one.</param>
    /// <param name="item">The item's new value.</param>
    /// <returns>The changed list.</returns>
    private static ImmutableArray<T> Put<T>(ImmutableArray<T> items, LineRef? line, T item)
    {
        return line is null ? items.Add(item) : items.SetItem(line.Index, item);
    }

    /// <summary>
    /// Gets income with a paycheck changed or added. When the change renames the earner's only paycheck, the
    /// deductions taken from that earner's pay follow the new name.
    /// </summary>
    /// <param name="income">The income.</param>
    /// <param name="line">The paycheck changed; <see langword="null"/> to add one.</param>
    /// <param name="paycheck">The paycheck's new values.</param>
    /// <returns>The changed income.</returns>
    private static Income WithPaycheck(Income income, LineRef? line, Paycheck paycheck)
    {
        ImmutableArray<Paycheck> paychecks = Put(income.Paychecks, line, paycheck);
        PersonName? earlier = line is null ? null : income.Paychecks[line.Index].Earner;
        if (earlier is not PersonName renamed || renamed == paycheck.Earner || paychecks.Any(other => other.Earner == renamed))
        {
            return new Income { Paychecks = paychecks, Deductions = income.Deductions, FixedDeductions = income.FixedDeductions };
        }

        ImmutableArray<Deduction> deductions =
        [
            .. income.Deductions.Select(deduction => deduction.Earner == renamed ? Renamed(deduction, paycheck.Earner) : deduction),
        ];
        return new Income { Paychecks = paychecks, Deductions = deductions, FixedDeductions = income.FixedDeductions };
    }

    /// <summary>
    /// Gets a deduction taken from another earner's pay.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <param name="earner">The earner.</param>
    /// <returns>The changed deduction.</returns>
    private static Deduction Renamed(Deduction deduction, PersonName earner)
    {
        return new Deduction { Name = deduction.Name, Kind = deduction.Kind, Rate = deduction.Rate, Earner = earner };
    }

    /// <summary>
    /// Gets income with other deductions.
    /// </summary>
    /// <param name="income">The income.</param>
    /// <param name="deductions">The deductions that are a share of pay.</param>
    /// <param name="fixedDeductions">The deductions of a set amount.</param>
    /// <returns>The changed income.</returns>
    private static Income WithDeductions(
        Income income,
        ImmutableArray<Deduction> deductions,
        ImmutableArray<FixedDeduction> fixedDeductions)
    {
        return new Income { Paychecks = income.Paychecks, Deductions = deductions, FixedDeductions = fixedDeductions };
    }

    /// <summary>
    /// Gets the budget with an expense changed or added.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="kind">Which expenses: the rent, the fixed or the variable expenses.</param>
    /// <param name="line">The expense changed; <see langword="null"/> to add one.</param>
    /// <param name="expense">The expense's new values.</param>
    /// <returns>The changed budget.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind is not an expense.</exception>
    private static Budget WithExpense(Budget budget, LineKind kind, LineRef? line, BudgetLine expense)
    {
        return kind switch
        {
            LineKind.Housing =>
                WithExpenses(budget, new Housing { Kind = budget.Housing.Kind, Payment = expense }, budget.FixedExpenses, budget.VariableExpenses),
            LineKind.FixedExpense =>
                WithExpenses(budget, budget.Housing, Put(budget.FixedExpenses, line, expense), budget.VariableExpenses),
            LineKind.VariableExpense =>
                WithExpenses(budget, budget.Housing, budget.FixedExpenses, Put(budget.VariableExpenses, line, expense)),
            _ =>
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "The kind of line is not an expense."),
        };
    }

    /// <summary>
    /// Gets the budget with other income.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="income">The income.</param>
    /// <returns>The changed budget.</returns>
    private static Budget WithIncome(Budget budget, Income income)
    {
        return new Budget
        {
            Starts = budget.Starts,
            Income = income,
            Housing = budget.Housing,
            FixedExpenses = budget.FixedExpenses,
            VariableExpenses = budget.VariableExpenses,
        };
    }

    /// <summary>
    /// Gets the budget with other expenses.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="housing">The housing.</param>
    /// <param name="fixedExpenses">The fixed expenses.</param>
    /// <param name="variableExpenses">The variable expenses.</param>
    /// <returns>The changed budget.</returns>
    private static Budget WithExpenses(
        Budget budget,
        Housing housing,
        ImmutableArray<BudgetLine> fixedExpenses,
        ImmutableArray<BudgetLine> variableExpenses)
    {
        return new Budget
        {
            Starts = budget.Starts,
            Income = budget.Income,
            Housing = housing,
            FixedExpenses = fixedExpenses,
            VariableExpenses = variableExpenses,
        };
    }

    #endregion Private Methods
}
