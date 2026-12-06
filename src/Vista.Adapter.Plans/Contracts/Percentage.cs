namespace Vista.Adapter.Plans.Contracts;

using System;

/// <summary>
/// A percentage, such as a deduction's rate of gross pay: 7.65 is 7.65 percent. It is never negative, and it may pass
/// 100, as rent can when it is more than a month's gross pay.
/// </summary>
public readonly record struct Percentage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Percentage"/> class.
    /// </summary>
    /// <param name="percent">The percentage, zero or more.</param>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is negative.</exception>
    public Percentage(decimal percent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percent);
        this.Percent = percent;
    }

    /// <summary>
    /// Gets the percentage: 7.65 is 7.65 percent.
    /// </summary>
    public decimal Percent { get; }
}
