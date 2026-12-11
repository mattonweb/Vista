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
    /// <param name="editing">
    /// The budget summarized, when its lines can be edited from the summary; <see langword="null"/> to show it only to
    /// read.
    /// </param>
    public SummaryViewModel(BudgetSummary summary, Budget? editing)
    {
        ArgumentNullException.ThrowIfNull(summary);
        int percentages = editing is null ? 0 : editing.Income.Deductions.Length;
        this.IsEditable = editing is not null;
        this.IncomeRows =
        [
            .. summary.Paychecks.Select((line, index) => Row(line, this.Ref(LineKind.Paycheck, index))),
            Row("Gross pay", summary.GrossPay, null, true, null),
            .. summary.Deductions.Select((line, index) => Deducted(line, this.DeductionRef(index, percentages))),
            Row("Take-home pay", summary.TakeHomePay, summary.TakeHomeShareOfGrossPay, true, null),
        ];
        this.FixedRows =
        [
            Row(summary.Housing, this.Ref(LineKind.Housing, 0)),
            .. summary.FixedExpenses.Select((line, index) => Row(line, this.Ref(LineKind.FixedExpense, index))),
            Row("Fixed expenses", summary.FixedTotal, summary.FixedShareOfExpenses, true, null),
        ];
        this.VariableRows =
        [
            .. summary.VariableExpenses.Select((line, index) => Row(line, this.Ref(LineKind.VariableExpense, index))),
            Row("Variable expenses", summary.VariableTotal, summary.VariableShareOfExpenses, true, null),
        ];
        bool isShort = summary.Difference.Monthly.Dollars < 0m;
        this.ResultRows =
        [
            Row("Take-home pay", summary.TakeHomePay, null, false, null),
            Row("Expenses", summary.ExpenseTotal, null, false, null),
            Row(isShort ? "Short" : "Left over", summary.Difference, null, true, null),
        ];
        this.Headline = string.Create(
            Dollars,
            $"Take-home pay {Formats.Money(summary.TakeHomePay.Monthly)} · Expenses {Formats.Money(summary.ExpenseTotal.Monthly)} · {(isShort ? "Short" : "Left over")} {Formats.Money(summary.Difference.Monthly)} a month");
        this.HousingShare = HousingShareText(summary.HousingShareOfGrossPay);
        this.IsShort = isShort;
        this.MonthRows = [.. summary.Months.Select(month => MonthRowFor(month, month == summary.TightestMonth))];
        this.TightestMonth = Formats.TightestMonth(summary.TightestMonth);
        this.IsMonthByMonthShown = summary.MonthsDiffer;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets a value indicating whether the budget's lines can be edited from the summary.
    /// </summary>
    public bool IsEditable { get; }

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
    /// Gets a value indicating whether the month-by-month view shows: only when a bill has a due month or an expense
    /// starts or ends within the twelve months, since the months are otherwise all alike.
    /// </summary>
    public bool IsMonthByMonthShown { get; }

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Gets a row for an amount.
    /// </summary>
    /// <param name="label">The row's label.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="share">The row's share of what its section is measured against; <see langword="null"/> for none.</param>
    /// <param name="isTotal">Whether the row is a total.</param>
    /// <param name="line">The budget line the row shows, when it can be edited; otherwise <see langword="null"/>.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(string label, BudgetAmount amount, Percentage? share, bool isTotal, LineRef? line)
    {
        return new SummaryRow
        {
            Label = label,
            Monthly = Formats.Money(amount.Monthly),
            Yearly = Formats.Money(amount.Yearly),
            Share = Formats.Share(share),
            IsTotal = isTotal,
            Line = line,
        };
    }

    /// <summary>
    /// Gets a row for an expense line of the summary.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="lineRef">The budget line it shows, when it can be edited; otherwise <see langword="null"/>.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Row(SummaryLine line, LineRef? lineRef)
    {
        string label = line.Name.Value + Formats.During(line.FirstMonth, line.LastMonth);
        return Row(label, line.Amount, line.Share, false, lineRef);
    }

    /// <summary>
    /// Gets a row for a deduction, its amount shown as taken away.
    /// </summary>
    /// <param name="line">The deduction's line.</param>
    /// <param name="lineRef">The deduction, when it can be edited; otherwise <see langword="null"/>.</param>
    /// <returns>The row.</returns>
    private static SummaryRow Deducted(SummaryLine line, LineRef? lineRef)
    {
        BudgetAmount taken = new BudgetAmount
        {
            Monthly = new Money(-line.Amount.Monthly.Dollars),
            Yearly = new Money(-line.Amount.Yearly.Dollars),
        };
        return Row(line.Name.Value, taken, line.Share, false, lineRef);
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
            Month = Formats.MonthName(month.Month),
            TakeHomePay = Formats.Money(month.TakeHomePay),
            Expenses = Formats.Money(month.Expenses),
            Difference = Formats.Money(month.Difference),
            IsTightest = isTightest,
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

    /// <summary>
    /// Gets the reference to a budget line, when the summary's lines can be edited.
    /// </summary>
    /// <param name="kind">The line's kind.</param>
    /// <param name="index">Its place in the budget's list of its kind.</param>
    /// <returns>The reference; <see langword="null"/> when the summary is only to read.</returns>
    private LineRef? Ref(LineKind kind, int index)
    {
        return this.IsEditable ? new LineRef { Kind = kind, Index = index } : null;
    }

    /// <summary>
    /// Gets the reference to a deduction from its place among the summary's deductions, where the deductions that are
    /// a share of pay come before those of a set amount.
    /// </summary>
    /// <param name="index">Its place among the summary's deductions.</param>
    /// <param name="percentages">How many deductions are a share of pay.</param>
    /// <returns>The reference; <see langword="null"/> when the summary is only to read.</returns>
    private LineRef? DeductionRef(int index, int percentages)
    {
        return index < percentages
            ? this.Ref(LineKind.Deduction, index)
            : this.Ref(LineKind.FixedDeduction, index - percentages);
    }

    #endregion Private Methods
}
