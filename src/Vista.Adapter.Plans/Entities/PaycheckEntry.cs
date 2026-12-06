namespace Vista.Adapter.Plans.Entities;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A paycheck, as a plan file holds one.
/// </summary>
internal sealed record PaycheckEntry
{
    /// <summary>
    /// Gets the earner's name.
    /// </summary>
    required public string Earner { get; init; }

    /// <summary>
    /// Gets one paycheck's gross pay, in dollars.
    /// </summary>
    required public decimal GrossPay { get; init; }

    /// <summary>
    /// Gets how often the paycheck arrives.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
