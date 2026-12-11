namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.Linq;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The budget page: a budget summed up as a short report. A headline gives what is left over each month, and a card
/// for each group of lines gives its total, and a last card compares the budget with the 50-30-20 guide; the details
/// give every line.
/// </summary>
internal sealed class ReportViewModel
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportViewModel"/> class.
    /// </summary>
    /// <param name="summary">The budget's summary.</param>
    public ReportViewModel(BudgetSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        Money leftOver = summary.Difference.Monthly;
        bool isShort = leftOver.Dollars < 0m;
        this.LeftOverLabel = isShort ? "Short each month" : "Left over each month";
        this.LeftOver = Formats.Money(new Money(Math.Abs(leftOver.Dollars)));
        this.IsShort = isShort;
        this.TakeHomePay = Formats.Money(summary.TakeHomePay.Monthly);
        this.Expenses = Formats.Money(summary.ExpenseTotal.Monthly);
        this.SavedFromPay = Formats.Money(summary.SavedFromPay.Monthly);
        this.TightestMonth = summary.MonthsDiffer ? Formats.TightestMonth(summary.TightestMonth) : string.Empty;
        this.IncomeNote = IncomeNoteText(summary);
        this.FixedTotal = Formats.Money(summary.FixedTotal.Monthly);
        this.FixedNote = GroupNote(summary.FixedShareOfExpenses, [summary.Housing, .. summary.FixedExpenses]);
        this.VariableTotal = Formats.Money(summary.VariableTotal.Monthly);
        this.VariableNote = GroupNote(summary.VariableShareOfExpenses, summary.VariableExpenses);
        SpendingSplit split = summary.Split;
        this.Split =
        [
            Part(split.Needs, 50),
            Part(split.Wants, 30),
            Part(split.Savings, 20),
        ];
        this.SplitNote = SplitNoteText(split.AfterTaxPay.Monthly, leftOver);
        this.IsSplitShown = split.AfterTaxPay.Monthly.Dollars > 0m;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets what the headline figure is: left over each month, or short each month.
    /// </summary>
    public string LeftOverLabel { get; }

    /// <summary>
    /// Gets the headline figure: what is left over each month, or how much a month falls short.
    /// </summary>
    public string LeftOver { get; }

    /// <summary>
    /// Gets a value indicating whether the budget falls short each month.
    /// </summary>
    public bool IsShort { get; }

    /// <summary>
    /// Gets a month's take-home pay.
    /// </summary>
    public string TakeHomePay { get; }

    /// <summary>
    /// Gets a month's expenses.
    /// </summary>
    public string Expenses { get; }

    /// <summary>
    /// Gets what is set aside from a month's pay as savings.
    /// </summary>
    public string SavedFromPay { get; }

    /// <summary>
    /// Gets the sentence that names the month with the least left over; empty when every month is alike.
    /// </summary>
    public string TightestMonth { get; }

    /// <summary>
    /// Gets a value indicating whether the months differ, so the tightest month is named.
    /// </summary>
    public bool IsTightestMonthShown => this.TightestMonth.Length > 0;

    /// <summary>
    /// Gets the income card's note: take-home pay's share of gross pay.
    /// </summary>
    public string IncomeNote { get; }

    /// <summary>
    /// Gets a month's fixed expenses, housing included.
    /// </summary>
    public string FixedTotal { get; }

    /// <summary>
    /// Gets the fixed expenses card's note: their share of expenses, how many lines, and the largest.
    /// </summary>
    public string FixedNote { get; }

    /// <summary>
    /// Gets a month's variable expenses.
    /// </summary>
    public string VariableTotal { get; }

    /// <summary>
    /// Gets the variable expenses card's note: their share of expenses, how many lines, and the largest.
    /// </summary>
    public string VariableNote { get; }

    /// <summary>
    /// Gets the 50-30-20 check: needs, wants and savings, each with its share of pay after tax and the guide's.
    /// </summary>
    public ImmutableArray<SplitRow> Split { get; }

    /// <summary>
    /// Gets the 50-30-20 card's note: what the shares are of, and what the savings include.
    /// </summary>
    public string SplitNote { get; }

    /// <summary>
    /// Gets a value indicating whether the 50-30-20 card is shown: only when there is pay after tax to divide.
    /// </summary>
    public bool IsSplitShown { get; }

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Gets the income card's note.
    /// </summary>
    /// <param name="summary">The budget's summary.</param>
    /// <returns>The note, such as 67.1% of $10,400.00 gross pay.</returns>
    private static string IncomeNoteText(BudgetSummary summary)
    {
        string grossPay = Formats.Money(summary.GrossPay.Monthly);
        Percentage? share = summary.TakeHomeShareOfGrossPay;
        return share is null ? $"{grossPay} gross pay" : $"{Formats.Share(share)} of {grossPay} gross pay";
    }

    /// <summary>
    /// Gets one part of the 50-30-20 check.
    /// </summary>
    /// <param name="part">The part: needs, wants or savings.</param>
    /// <param name="guide">The guide's share for the part, in percent.</param>
    /// <returns>The row.</returns>
    private static SplitRow Part(SummaryLine part, int guide)
    {
        decimal percent = part.Share?.Percent ?? 0m;
        return new SplitRow
        {
            Label = part.Name.Value,
            Amount = Formats.Money(part.Amount.Monthly),
            Share = Formats.Share(part.Share),
            Guide = $"guide {guide}%",
            Bar = (double)Math.Min(percent, 100m),
        };
    }

    /// <summary>
    /// Gets the 50-30-20 card's note.
    /// </summary>
    /// <param name="afterTaxPay">A month's pay after tax.</param>
    /// <param name="leftOver">What a month leaves over, or the shortfall when it is negative.</param>
    /// <returns>
    /// The note, such as Shares of $8,356.40 a month after tax. Savings include the $3,472.07 left over.
    /// </returns>
    private static string SplitNoteText(Money afterTaxPay, Money leftOver)
    {
        string of = $"Shares of {Formats.Money(afterTaxPay)} a month after tax.";
        if (leftOver.Dollars < 0m)
        {
            return $"{of} Savings are less the {Formats.Money(new Money(-leftOver.Dollars))} the budget is short.";
        }

        return $"{of} Savings include the {Formats.Money(leftOver)} left over.";
    }

    /// <summary>
    /// Gets an expense card's note.
    /// </summary>
    /// <param name="share">The group's share of every expense; <see langword="null"/> when there are none.</param>
    /// <param name="lines">The group's lines.</param>
    /// <returns>The note, such as 68.6% of expenses · 11 lines · largest is Rent.</returns>
    private static string GroupNote(Percentage? share, ImmutableArray<SummaryLine> lines)
    {
        string count = lines.Length == 1 ? "1 line" : $"{lines.Length} lines";
        SummaryLine? largest = lines
            .Where(line => line.Amount.Yearly.Dollars > 0m)
            .OrderByDescending(line => line.Amount.Yearly.Dollars)
            .FirstOrDefault();
        string[] parts =
        [
            share is null ? string.Empty : $"{Formats.Share(share)} of expenses",
            count,
            largest is null ? string.Empty : $"largest is {largest.Name.Value}",
        ];
        return string.Join(" · ", parts.Where(part => part.Length > 0));
    }

    #endregion Private Methods
}
