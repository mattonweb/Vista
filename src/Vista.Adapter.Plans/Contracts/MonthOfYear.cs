namespace Vista.Adapter.Plans.Contracts;

using System;

/// <summary>
/// A month of the year with no year attached, such as March: the month a yearly, twice-a-year or quarterly bill comes
/// due.
/// </summary>
public readonly record struct MonthOfYear
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MonthOfYear"/> class.
    /// </summary>
    /// <param name="month">The month, from 1 for January to 12 for December.</param>
    /// <exception cref="ArgumentOutOfRangeException">The month is out of range.</exception>
    public MonthOfYear(int month)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        this.Month = month;
    }

    /// <summary>
    /// Gets the month, from 1 for January to 12 for December.
    /// </summary>
    public int Month { get; }
}
