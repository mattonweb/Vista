namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// One named line of a budget's summary: a deduction or an expense, as a month's and a year's worth.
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
}
