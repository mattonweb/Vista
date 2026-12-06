namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// The household's home: whether it rents or owns, and the payment for it. The payment is kept apart from the other
/// fixed expenses so the budget can show it as a share of gross pay.
/// </summary>
public sealed record Housing
{
    /// <summary>
    /// Gets whether the household rents or owns.
    /// </summary>
    required public HousingKind Kind { get; init; }

    /// <summary>
    /// Gets the housing payment: the rent, for a renter.
    /// </summary>
    required public BudgetLine Payment { get; init; }
}
