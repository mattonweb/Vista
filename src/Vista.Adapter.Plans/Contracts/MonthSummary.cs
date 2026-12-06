namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// What one calendar month of a budget adds up to, with each bill that has a due month in the months it comes due and
/// everything else as a month's average. Amounts are rounded to the cent.
/// </summary>
public sealed record MonthSummary
{
    /// <summary>
    /// Gets the month.
    /// </summary>
    required public BudgetMonth Month { get; init; }

    /// <summary>
    /// Gets a month's take-home pay: a twelfth of the year's, until paydays have dates.
    /// </summary>
    required public Money TakeHomePay { get; init; }

    /// <summary>
    /// Gets the expenses that fall in the month.
    /// </summary>
    required public Money Expenses { get; init; }

    /// <summary>
    /// Gets take-home pay less the month's expenses: what is left over, or the shortfall when it is negative.
    /// </summary>
    required public Money Difference { get; init; }
}
