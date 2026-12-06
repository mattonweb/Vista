namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// One named line of a budget's summary: a deduction or an expense, as a month's and a year's worth, and its share of
/// what its section is measured against.
/// </summary>
public sealed record SummaryLine
{
    /// <summary>
    /// Gets the line's name.
    /// </summary>
    required public LineName Name { get; init; }

    /// <summary>
    /// Gets the line's amount.
    /// </summary>
    required public BudgetAmount Amount { get; init; }

    /// <summary>
    /// Gets the line's share, to a tenth of a percent: of gross pay for a deduction, of all expenses for an expense.
    /// <see langword="null"/> when there is nothing to measure it against.
    /// </summary>
    required public Percentage? Share { get; init; }
}
