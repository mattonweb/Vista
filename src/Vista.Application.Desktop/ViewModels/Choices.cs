namespace Vista.Application.Desktop.ViewModels;

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The entries of the wizard's drop-down lists, in the words the screen shows.
/// </summary>
internal static class Choices
{
    /// <summary>
    /// How many months the first and last month lists offer, from the month the budget starts: five years, long
    /// enough for most car loans.
    /// </summary>
    private const int MonthsOffered = 60;

    /// <summary>
    /// Gets how often a paycheck arrives or a bill comes due.
    /// </summary>
    public static IReadOnlyList<Choice<PaymentFrequency>> Frequencies { get; } = ImmutableArray.Create(
        new Choice<PaymentFrequency>(PaymentFrequency.Weekly, "Weekly"),
        new Choice<PaymentFrequency>(PaymentFrequency.EveryTwoWeeks, "Every two weeks"),
        new Choice<PaymentFrequency>(PaymentFrequency.TwiceAMonth, "Twice a month"),
        new Choice<PaymentFrequency>(PaymentFrequency.Monthly, "Monthly"),
        new Choice<PaymentFrequency>(PaymentFrequency.Quarterly, "Quarterly"),
        new Choice<PaymentFrequency>(PaymentFrequency.TwiceAYear, "Twice a year"),
        new Choice<PaymentFrequency>(PaymentFrequency.Yearly, "Yearly"));

    /// <summary>
    /// Gets a household member's place in the household.
    /// </summary>
    public static IReadOnlyList<Choice<HouseholdRole>> Roles { get; } = ImmutableArray.Create(
        new Choice<HouseholdRole>(HouseholdRole.Self, "Me"),
        new Choice<HouseholdRole>(HouseholdRole.Spouse, "Spouse or partner"),
        new Choice<HouseholdRole>(HouseholdRole.Child, "Child"));

    /// <summary>
    /// Gets what a deduction is for.
    /// </summary>
    public static IReadOnlyList<Choice<DeductionKind>> DeductionKinds { get; } = ImmutableArray.Create(
        new Choice<DeductionKind>(DeductionKind.Tax, "Tax"),
        new Choice<DeductionKind>(DeductionKind.Savings, "Savings"),
        new Choice<DeductionKind>(DeductionKind.Benefit, "Benefit"));

    /// <summary>
    /// Gets whether an expense is a need or a want.
    /// </summary>
    public static IReadOnlyList<Choice<Necessity>> Necessities { get; } = ImmutableArray.Create(
        new Choice<Necessity>(Necessity.Need, "Need"),
        new Choice<Necessity>(Necessity.Want, "Want"));

    /// <summary>
    /// Gets the month a quarterly, twice-a-year or yearly bill comes due, or none, to spread it evenly over the year.
    /// </summary>
    public static IReadOnlyList<Choice<MonthOfYear?>> DueMonths { get; } =
    [
        new Choice<MonthOfYear?>(null, "Spread evenly"),
        .. Enumerable.Range(1, 12).Select(month => new Choice<MonthOfYear?>(
            new MonthOfYear(month),
            CultureInfo.GetCultureInfo("en-US").DateTimeFormat.GetMonthName(month))),
    ];

    /// <summary>
    /// Gets the entry for a frequency.
    /// </summary>
    /// <param name="frequency">The frequency.</param>
    /// <returns>The entry.</returns>
    public static Choice<PaymentFrequency> For(PaymentFrequency frequency)
    {
        return Frequencies.First(choice => choice.Value == frequency);
    }

    /// <summary>
    /// Gets the entry for a household role.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <returns>The entry.</returns>
    public static Choice<HouseholdRole> For(HouseholdRole role)
    {
        return Roles.First(choice => choice.Value == role);
    }

    /// <summary>
    /// Gets the entry for a kind of deduction.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The entry.</returns>
    public static Choice<DeductionKind> For(DeductionKind kind)
    {
        return DeductionKinds.First(choice => choice.Value == kind);
    }

    /// <summary>
    /// Gets the entry for a need or a want.
    /// </summary>
    /// <param name="necessity">Need or want.</param>
    /// <returns>The entry.</returns>
    public static Choice<Necessity> For(Necessity necessity)
    {
        return Necessities.First(choice => choice.Value == necessity);
    }

    /// <summary>
    /// Gets the entry for a due month.
    /// </summary>
    /// <param name="month">The month; <see langword="null"/> for none.</param>
    /// <returns>The entry.</returns>
    public static Choice<MonthOfYear?> For(MonthOfYear? month)
    {
        return DueMonths.First(choice => choice.Value == month);
    }

    /// <summary>
    /// Gets the entry for the first month an expense is paid.
    /// </summary>
    /// <param name="month">The month; <see langword="null"/> for an expense already being paid.</param>
    /// <returns>The entry.</returns>
    public static Choice<BudgetMonth?> FirstMonth(BudgetMonth? month)
    {
        string label = month is BudgetMonth first ? Formats.MonthName(first) : "Already paying";
        return new Choice<BudgetMonth?>(month, label);
    }

    /// <summary>
    /// Gets the entry for the last month an expense is paid.
    /// </summary>
    /// <param name="month">The month; <see langword="null"/> for an expense with no end.</param>
    /// <returns>The entry.</returns>
    public static Choice<BudgetMonth?> LastMonth(BudgetMonth? month)
    {
        return new Choice<BudgetMonth?>(month, month is BudgetMonth last ? Formats.MonthName(last) : "No end");
    }

    /// <summary>
    /// Gets the first months an expense can be given: already paying, then each month of the five years from the month
    /// the budget starts, and the expense's own first month in its place when it is outside them.
    /// </summary>
    /// <param name="starts">The month the budget starts.</param>
    /// <param name="current">The expense's first month; <see langword="null"/> for none.</param>
    /// <returns>The entries.</returns>
    public static IReadOnlyList<Choice<BudgetMonth?>> FirstMonths(BudgetMonth starts, BudgetMonth? current)
    {
        return [FirstMonth(null), .. MonthsFrom(starts, current).Select(month => FirstMonth(month))];
    }

    /// <summary>
    /// Gets the last months an expense can be given: no end, then each month of the five years from the month the
    /// budget starts, and the expense's own last month in its place when it is outside them.
    /// </summary>
    /// <param name="starts">The month the budget starts.</param>
    /// <param name="current">The expense's last month; <see langword="null"/> for none.</param>
    /// <returns>The entries.</returns>
    public static IReadOnlyList<Choice<BudgetMonth?>> LastMonths(BudgetMonth starts, BudgetMonth? current)
    {
        return [LastMonth(null), .. MonthsFrom(starts, current).Select(month => LastMonth(month))];
    }

    /// <summary>
    /// Gets the entry for the paychecks a deduction is taken from.
    /// </summary>
    /// <param name="earner">The earner whose paychecks they are; <see langword="null"/> for every paycheck.</param>
    /// <returns>The entry.</returns>
    public static Choice<PersonName?> PayFrom(PersonName? earner)
    {
        return new Choice<PersonName?>(earner, earner is PersonName name ? name.Value : "All pay");
    }

    /// <summary>
    /// Gets the months the lists offer, in calendar order: five years from the month the budget starts, and a month an
    /// expense already has when it is outside them.
    /// </summary>
    /// <param name="starts">The month the budget starts.</param>
    /// <param name="current">The month the expense has; <see langword="null"/> for none.</param>
    /// <returns>The months.</returns>
    private static IEnumerable<BudgetMonth> MonthsFrom(BudgetMonth starts, BudgetMonth? current)
    {
        IEnumerable<BudgetMonth> offered = Enumerable.Range(0, MonthsOffered).Select(starts.AddMonths);
        return current is BudgetMonth month ? offered.Append(month).Distinct().Order() : offered;
    }
}
