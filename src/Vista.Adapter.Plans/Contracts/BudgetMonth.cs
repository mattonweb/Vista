namespace Vista.Adapter.Plans.Contracts;

using System;

/// <summary>
/// A calendar month, such as December 2026: the month a budget starts in.
/// </summary>
public readonly record struct BudgetMonth
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetMonth"/> class.
    /// </summary>
    /// <param name="year">The year, from 1 to 9999.</param>
    /// <param name="month">The month, from 1 for January to 12 for December.</param>
    /// <exception cref="ArgumentOutOfRangeException">The year or the month is out of range.</exception>
    public BudgetMonth(int year, int month)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        this.Year = year;
        this.Month = month;
    }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Gets the month, from 1 for January to 12 for December.
    /// </summary>
    public int Month { get; }

    /// <summary>
    /// Gets the month a number of months later, crossing into later years as needed.
    /// </summary>
    /// <param name="months">How many months later; zero for this month.</param>
    /// <returns>The later month.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is negative, or the later month is after 9999.</exception>
    public BudgetMonth AddMonths(int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(months);
        int monthsSinceYearOne = ((this.Year - 1) * 12) + (this.Month - 1) + months;
        return new BudgetMonth((monthsSinceYearOne / 12) + 1, (monthsSinceYearOne % 12) + 1);
    }
}
