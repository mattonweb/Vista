namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// An amount of money in US dollars. It may be negative, as a monthly shortfall is.
/// </summary>
public readonly record struct Money
{
    /// <summary>
    /// No money.
    /// </summary>
    public static readonly Money Zero = new Money(0m);

    /// <summary>
    /// Initializes a new instance of the <see cref="Money"/> class.
    /// </summary>
    /// <param name="dollars">The amount in dollars.</param>
    public Money(decimal dollars)
    {
        this.Dollars = dollars;
    }

    /// <summary>
    /// Gets the amount in dollars.
    /// </summary>
    public decimal Dollars { get; }
}
