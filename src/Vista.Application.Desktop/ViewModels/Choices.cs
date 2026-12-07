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
    /// Gets the entry for the paychecks a deduction is taken from.
    /// </summary>
    /// <param name="earner">The earner whose paychecks they are; <see langword="null"/> for every paycheck.</param>
    /// <returns>The entry.</returns>
    public static Choice<PersonName?> PayFrom(PersonName? earner)
    {
        return new Choice<PersonName?>(earner, earner is PersonName name ? name.Value : "All pay");
    }
}
