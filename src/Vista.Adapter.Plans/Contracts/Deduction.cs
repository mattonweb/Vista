namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A share of gross pay that does not reach take-home pay: a tax, or money set aside. Until Vista works out taxes, a
/// tax is one effective rate the person enters.
/// </summary>
public sealed record Deduction
{
    /// <summary>
    /// Gets the deduction's name, such as FICA or 401(k).
    /// </summary>
    required public LineName Name { get; init; }

    /// <summary>
    /// Gets what the deduction is for.
    /// </summary>
    required public DeductionKind Kind { get; init; }

    /// <summary>
    /// Gets the share of gross pay deducted.
    /// </summary>
    required public Percentage Rate { get; init; }
}
