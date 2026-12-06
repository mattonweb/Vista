namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// An amount in a budget's summary, a month's worth and a year's worth, each rounded to the cent.
/// </summary>
public sealed record BudgetAmount
{
    /// <summary>
    /// Gets a month's worth: a year's worth divided by twelve.
    /// </summary>
    required public Money Monthly { get; init; }

    /// <summary>
    /// Gets a year's worth.
    /// </summary>
    required public Money Yearly { get; init; }
}
