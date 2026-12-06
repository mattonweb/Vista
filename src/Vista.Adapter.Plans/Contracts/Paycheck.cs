namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A W-2 paycheck: one earner's gross pay, before any deduction, and how often it arrives.
/// </summary>
public sealed record Paycheck
{
    /// <summary>
    /// Gets the name of the household member who earns it.
    /// </summary>
    required public PersonName Earner { get; init; }

    /// <summary>
    /// Gets the gross pay of one paycheck.
    /// </summary>
    required public Money GrossPay { get; init; }

    /// <summary>
    /// Gets how often the paycheck arrives.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
