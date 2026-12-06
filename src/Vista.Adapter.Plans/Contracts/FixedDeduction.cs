namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A set dollar amount taken from pay before it reaches take-home pay, such as a health insurance premium. Unlike a
/// <see cref="Deduction"/>, it does not change with gross pay.
/// </summary>
public sealed record FixedDeduction
{
    /// <summary>
    /// Gets the deduction's name, such as Health insurance.
    /// </summary>
    required public LineName Name { get; init; }

    /// <summary>
    /// Gets what the deduction is for.
    /// </summary>
    required public DeductionKind Kind { get; init; }

    /// <summary>
    /// Gets the amount taken each time, in dollars.
    /// </summary>
    required public Money Amount { get; init; }

    /// <summary>
    /// Gets how often it is taken: usually how often the paycheck it comes out of arrives.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
