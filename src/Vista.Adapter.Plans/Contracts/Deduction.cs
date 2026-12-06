namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A share of gross pay that does not reach take-home pay: a tax, or money set aside. Until Vista works out taxes, a
/// tax is one effective rate the person enters. It is a share of every paycheck, or of one earner's alone, as each
/// person's own 401(k) contribution is.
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

    /// <summary>
    /// Gets the household member whose paychecks it is taken from; <see langword="null"/> when it is taken from every
    /// paycheck. A deduction from a person with no paycheck takes nothing.
    /// </summary>
    public PersonName? Earner { get; init; }
}
