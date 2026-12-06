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
            Row("Gross pay", summary.GrossPay, null, false),
            .. summary.Deductions.Select(Deducted),
            Row("Take-home pay", summary.TakeHomePay, summary.TakeHomeShareOfGrossPay, true),
        ];
        this.FixedRows =
        [
            Row(summary.Housing),
            .. summary.FixedExpenses.Select(Row),
            Row("Fixed expenses", summary.FixedTotal, summary.FixedShareOfExpenses, true),
        ];
        this.VariableRows =
        [
            .. summary.VariableExpenses.Select(Row),
            Row("Variable expenses", summary.VariableTotal, summary.VariableShareOfExpenses, true),
        ];
        bool isShort = summary.Difference.Monthly.Dollars < 0m;
        this.ResultRows =
        [
            Row("Take-home pay", summary.TakeHomePay, null, false),
            Row("Expenses", summary.ExpenseTotal, null, false),
            Row(isShort ? "Short" : "Left over", summary.Difference, null, true),
        ];
        this.Headline = string.Create(
            Dollars,
            $"Take-home pay {Format(summary.TakeHomePay.Monthly)} · Expenses {Format(summary.ExpenseTotal.Monthly)} · {(isShort ? "Short" : "Left over")} {Format(summary.Difference.Monthly)} a month");
        this.HousingShare = HousingShareText(summary.HousingShareOfGrossPay);
        this.IsShort = isShort;
        this.MonthRows = [.. summary.Months.Select(month => MonthRowFor(month, month == summary.TightestMonth))];
        this.TightestMonth = TightestMonthText(summary.TightestMonth);
        this.IsMonthByMonthShown = summary.HasDueMonths;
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

    /// <summary>
    /// Gets the budget's first twelve months, each with its bills in the months they come due.
    /// </summary>
    public IReadOnlyList<MonthRow> MonthRows { get; }

    /// <summary>
    /// Gets the month with the least left over, in a sentence.
    /// </summary>
    public string TightestMonth { get; }

    /// <summary>
    /// Gets a value indicating whether the month-by-month view shows: only when a bill has a due month, since the
    /// months are otherwise all alike.
    /// </summary>
    public bool IsMonthByMonthShown { get; }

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
    /// Formats a share as a percentage to a tenth.
    /// </summary>
    /// <param name="share">The share; <see langword="null"/> for none.</param>
    /// <returns>The text, such as 12.5%, or an empty string.</returns>
    private static string Format(Percentage? share)
    {
        return share is null ? string.Empty : string.Create(Dollars, $"{share.Value.Percent:0.0}%");
    }

    /// <summary>
    /// Gets a row for an amount.
    /// </summary>
    /// <param name="label">The row's label.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="share">The row's share of what its section is measured against; <see langword="null"/> for none.</param>
    /// <param name="isTotal">Whether the row is a total.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(string label, BudgetAmount amount, Percentage? share, bool isTotal)
    {
        return new SummaryRow
        {
            Label = label,
            Monthly = Format(amount.Monthly),
            Yearly = Format(amount.Yearly),
            Share = Format(share),
            IsTotal = isTotal,
        };
    }

    /// <summary>
    /// Gets a row for an expense line of the summary.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(SummaryLine line)
    {
        return Row(line.Name.Value, line.Amount, line.Share, false);
    }

    /// <summary>
    /// Gets a row for a deduction, its amount shown as taken away.
    /// </summary>
    /// <param name="line">The deduction's line.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Deducted(SummaryLine line)
    {
        BudgetAmount taken = new BudgetAmount
        {
            Monthly = new Money(-line.Amount.Monthly.Dollars),
            Yearly = new Money(-line.Amount.Yearly.Dollars),
        };
        return Row(line.Name.Value, taken, line.Share, false);
    }

    /// <summary>
    /// Formats a month as its name and year.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <returns>The text, such as March 2027.</returns>
    private static string MonthName(BudgetMonth month)
    {
        return new DateOnly(month.Year, month.Month, 1).ToString("MMMM yyyy", Dollars);
    }

    /// <summary>
    /// Gets a row for one month of the month-by-month view.
    /// </summary>
    /// <param name="month">The month's summary.</param>
    /// <param name="isTightest">Whether it is the month with the least left over.</param>
    /// <returns>The row.</returns>
    private static MonthRow MonthRowFor(MonthSummary month, bool isTightest)
    {
        return new MonthRow
        {
            Month = MonthName(month.Month),
            TakeHomePay = Format(month.TakeHomePay),
            Expenses = Format(month.Expenses),
            Difference = Format(month.Difference),
            IsTightest = isTightest,
        };
    }

    /// <summary>
    /// Gets the sentence that names the month with the least left over.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <returns>The sentence.</returns>
    private static string TightestMonthText(MonthSummary month)
    {
        Money difference = month.Difference;
        return difference.Dollars < 0m
            ? string.Create(Dollars, $"{MonthName(month.Month)} is the tightest month: short {Format(new Money(-difference.Dollars))}.")
            : string.Create(Dollars, $"{MonthName(month.Month)} is the tightest month, with {Format(difference)} left over.");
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
