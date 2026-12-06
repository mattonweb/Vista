namespace Vista.Application.Desktop.DTOs;

/// <summary>
/// One month of a budget's month-by-month view as the screen shows it, formatted.
/// </summary>
internal sealed record MonthRow
{
    /// <summary>
    /// Gets the month, such as March 2027.
    /// </summary>
    required public string Month { get; init; }

    /// <summary>
    /// Gets the month's take-home pay, formatted as dollars.
    /// </summary>
    required public string TakeHomePay { get; init; }

    /// <summary>
    /// Gets the expenses that fall in the month, formatted as dollars.
    /// </summary>
    required public string Expenses { get; init; }

    /// <summary>
    /// Gets what is left over, or the shortfall as a negative amount, formatted as dollars.
    /// </summary>
    required public string Difference { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is the month with the least left over, which the screen sets in bold.
    /// </summary>
    required public bool IsTightest { get; init; }
}
