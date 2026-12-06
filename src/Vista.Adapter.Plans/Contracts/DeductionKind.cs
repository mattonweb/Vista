namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// What a paycheck deduction is for.
/// </summary>
public enum DeductionKind
{
    /// <summary>
    /// A tax: income tax, or FICA for Social Security and Medicare.
    /// </summary>
    Tax,

    /// <summary>
    /// Money set aside: a 401(k) contribution or a transfer to savings. Each becomes a transfer into an account when
    /// accounts arrive.
    /// </summary>
    Savings,

    /// <summary>
    /// The person's share of a workplace benefit: a health, dental or vision insurance premium.
    /// </summary>
    Benefit,
}
