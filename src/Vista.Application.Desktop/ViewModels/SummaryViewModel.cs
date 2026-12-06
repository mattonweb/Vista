namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// A budget's summary as the screen shows it, laid out as the monthly budget spreadsheet it replaces: income less
/// deductions, the fixed and the variable expenses, and what is left over.
/// </summary>
internal sealed class SummaryViewModel
{
    /// <summary>
    /// The culture amounts are written in: every amount in a plan is in US dollars, whatever Windows' own setting.
    /// </summary>
    private static readonly CultureInfo Dollars = CultureInfo.GetCultureInfo("en-US");

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SummaryViewModel"/> class.
    /// </summary>
    /// <param name="summary">The budget's summary.</param>
    public SummaryViewModel(BudgetSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        this.IncomeRows =
        [
            Row("Gross pay", summary.GrossPay),
            .. summary.Deductions.Select(Deducted),
            Total("Take-home pay", summary.TakeHomePay),
        ];
        this.FixedRows =
        [
            Row(summary.Housing),
            .. summary.FixedExpenses.Select(Row),
            Total("Fixed expenses", summary.FixedTotal),
        ];
        this.VariableRows =
        [
            .. summary.VariableExpenses.Select(Row),
            Total("Variable expenses", summary.VariableTotal),
        ];
        bool isShort = summary.Difference.Monthly.Dollars < 0m;
        this.ResultRows =
        [
            Row("Take-home pay", summary.TakeHomePay),
            Row("Expenses", summary.ExpenseTotal),
            Total(isShort ? "Short" : "Left over", summary.Difference),
        ];
        this.Headline = string.Create(
            Dollars,
            $"Take-home pay {Format(summary.TakeHomePay.Monthly)} · Expenses {Format(summary.ExpenseTotal.Monthly)} · {(isShort ? "Short" : "Left over")} {Format(summary.Difference.Monthly)} a month");
        this.HousingShare = HousingShareText(summary.HousingShareOfGrossPay);
        this.IsShort = isShort;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the income section: gross pay, each deduction, and take-home pay.
    /// </summary>
    public IReadOnlyList<SummaryRow> IncomeRows { get; }

    /// <summary>
    /// Gets the fixed expenses section: rent, each other fixed expense, and their total.
    /// </summary>
    public IReadOnlyList<SummaryRow> FixedRows { get; }

    /// <summary>
    /// Gets the variable expenses section: each expense and their total.
    /// </summary>
    public IReadOnlyList<SummaryRow> VariableRows { get; }

    /// <summary>
    /// Gets the bottom line: take-home pay, expenses, and what is left over or short.
    /// </summary>
    public IReadOnlyList<SummaryRow> ResultRows { get; }

    /// <summary>
    /// Gets the month's bottom line in one sentence, for the wizard's footer.
    /// </summary>
    public string Headline { get; }

    /// <summary>
    /// Gets rent as a share of gross pay, in a sentence; an empty string when there is no gross pay.
    /// </summary>
    public string HousingShare { get; }

    /// <summary>
    /// Gets a value indicating whether expenses are more than take-home pay.
    /// </summary>
    public bool IsShort { get; }

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Formats money as US dollars and cents.
    /// </summary>
    /// <param name="money">The money.</param>
    /// <returns>The text, such as $1,234.56 or -$12.00.</returns>
    private static string Format(Money money)
    {
        return money.Dollars.ToString("C2", Dollars);
    }

    /// <summary>
    /// Gets a row for an amount.
    /// </summary>
    /// <param name="label">The row's label.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(string label, BudgetAmount amount)
    {
        return new SummaryRow
        {
            Label = label,
            Monthly = Format(amount.Monthly),
            Yearly = Format(amount.Yearly),
            IsTotal = false,
        };
    }

    /// <summary>
    /// Gets a row for a line of the summary.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(SummaryLine line)
    {
        return Row(line.Name.Value, line.Amount);
    }

    /// <summary>
    /// Gets a row for a deduction, its amount shown as taken away.
    /// </summary>
    /// <param name="line">The deduction's line.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Deducted(SummaryLine line)
    {
        return new SummaryRow
        {
            Label = line.Name.Value,
            Monthly = Format(new Money(-line.Amount.Monthly.Dollars)),
            Yearly = Format(new Money(-line.Amount.Yearly.Dollars)),
            IsTotal = false,
        };
    }

    /// <summary>
    /// Gets a total's row.
    /// </summary>
    /// <param name="label">The row's label.</param>
    /// <param name="amount">The total.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Total(string label, BudgetAmount amount)
    {
        return new SummaryRow
        {
            Label = label,
            Monthly = Format(amount.Monthly),
            Yearly = Format(amount.Yearly),
            IsTotal = true,
        };
    }

    /// <summary>
    /// Gets the sentence that gives rent as a share of gross pay.
    /// </summary>
    /// <param name="share">The share; <see langword="null"/> when there is no gross pay.</param>
    /// <returns>The sentence, or an empty string.</returns>
    private static string HousingShareText(Percentage? share)
    {
        if (share is null)
        {
            return string.Empty;
        }

        return string.Create(Dollars, $"Rent is {share.Value.Percent:0.0}% of gross pay.");
    }

    #endregion Private Methods
}
