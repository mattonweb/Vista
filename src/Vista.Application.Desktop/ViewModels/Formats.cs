namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Globalization;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Writes a budget's amounts, shares and months as the screen shows them. Every amount in a plan is in US dollars,
/// so they are written the US way whatever Windows' own setting.
/// </summary>
internal static class Formats
{
    /// <summary>
    /// The culture amounts and months are written in.
    /// </summary>
    private static readonly CultureInfo UnitedStates = CultureInfo.GetCultureInfo("en-US");

    #region Public Methods

    /// <summary>
    /// Formats money as US dollars and cents.
    /// </summary>
    /// <param name="money">The money.</param>
    /// <returns>The text, such as $1,234.56 or -$12.00.</returns>
    public static string Money(Money money)
    {
        return money.Dollars.ToString("C2", UnitedStates);
    }

    /// <summary>
    /// Formats a share as a percentage to a tenth.
    /// </summary>
    /// <param name="share">The share; <see langword="null"/> for none.</param>
    /// <returns>The text, such as 12.5%, or an empty string.</returns>
    public static string Share(Percentage? share)
    {
        return share is null ? string.Empty : string.Create(UnitedStates, $"{share.Value.Percent:0.0}%");
    }

    /// <summary>
    /// Formats a month as its name and year.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <returns>The text, such as March 2027.</returns>
    public static string MonthName(BudgetMonth month)
    {
        return new DateOnly(month.Year, month.Month, 1).ToString("MMMM yyyy", UnitedStates);
    }

    /// <summary>
    /// Formats the months an expense is paid, to follow its name: nothing for one paid throughout.
    /// </summary>
    /// <param name="first">The first month it is paid, when it starts after the budget does.</param>
    /// <param name="last">The last month it is paid, when it ends.</param>
    /// <returns>The text, such as " (until March 2027)", or an empty string.</returns>
    public static string During(BudgetMonth? first, BudgetMonth? last)
    {
        return (first, last) switch
        {
            (BudgetMonth from, BudgetMonth until) =>
                $" ({MonthName(from)} to {MonthName(until)})",
            (BudgetMonth from, null) =>
                $" (from {MonthName(from)})",
            (null, BudgetMonth until) =>
                $" (until {MonthName(until)})",
            _ =>
                string.Empty,
        };
    }

    /// <summary>
    /// Gets the sentence that names the month with the least left over.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <returns>The sentence.</returns>
    public static string TightestMonth(MonthSummary month)
    {
        ArgumentNullException.ThrowIfNull(month);
        Money difference = month.Difference;
        return difference.Dollars < 0m
            ? $"{MonthName(month.Month)} is the tightest month: short {Money(new Money(-difference.Dollars))}."
            : $"{MonthName(month.Month)} is the tightest month, with {Money(difference)} left over.";
    }

    #endregion Public Methods
}
