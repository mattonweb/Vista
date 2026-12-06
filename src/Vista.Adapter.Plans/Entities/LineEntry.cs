namespace Vista.Adapter.Plans.Entities;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A budget line, as a plan file holds one.
/// </summary>
internal sealed record LineEntry
{
    /// <summary>
    /// Gets the line's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets one payment, in dollars.
    /// </summary>
    required public decimal Amount { get; init; }

    /// <summary>
    /// Gets how often the payment comes due.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
