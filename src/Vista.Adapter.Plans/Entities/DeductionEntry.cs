namespace Vista.Adapter.Plans.Entities;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A deduction from gross pay, as a plan file holds one.
/// </summary>
internal sealed record DeductionEntry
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
    /// Gets the share of gross pay deducted, as a percentage.
    /// </summary>
    required public decimal Rate { get; init; }
}
