namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// How often a paycheck arrives or a bill comes due.
/// </summary>
public enum PaymentFrequency
{
    /// <summary>
    /// Every week: 52 times a year.
    /// </summary>
    Weekly,

    /// <summary>
    /// Every other week: 26 times a year, so two months a year have three.
    /// </summary>
    EveryTwoWeeks,

    /// <summary>
    /// Twice a month, as on the 15th and the last day: 24 times a year.
    /// </summary>
    TwiceAMonth,

    /// <summary>
    /// Once a month.
    /// </summary>
    Monthly,

    /// <summary>
    /// Every three months: 4 times a year.
    /// </summary>
    Quarterly,

    /// <summary>
    /// Every six months: twice a year.
    /// </summary>
    TwiceAYear,

    /// <summary>
    /// Once a year.
    /// </summary>
    Yearly,
}
