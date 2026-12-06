namespace Vista.Adapter.Plans.Entities;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A deduction of a set dollar amount, as a plan file holds one.
/// </summary>
internal sealed record FixedDeductionEntry
{
    /// <summary>
    /// Gets the deduction's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets what the deduction is for.
    /// </summary>
    required public DeductionKind Kind { get; init; }

    /// <summary>
    /// Gets the amount taken each time, in dollars.
    /// </summary>
    required public decimal Amount { get; init; }

    /// <summary>
    /// Gets how often it is taken.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
