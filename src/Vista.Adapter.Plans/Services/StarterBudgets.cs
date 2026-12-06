namespace Vista.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using System.Linq;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Gives the budget a new plan starts from. The figures are round, approximate US amounts in today's dollars, chosen
/// on 2026-12-06 from general knowledge of the publications each comment names; they are starting points for the
/// person to change, not advice, and are due to be checked against the current publications.
/// </summary>
internal sealed class StarterBudgets : IStarterBudgets
{
    /// <summary>
    /// Gross pay every two weeks: about $62,400 a year, near the Bureau of Labor Statistics' median usual earnings of
    /// a full-time wage and salary worker (about $1,200 a week). Every two weeks is the most common US pay period.
    /// </summary>
    private const decimal GrossPayEveryTwoWeeks = 2400m;

    #region Public Methods

    /// <inheritdoc/>
    public Budget ForRenter(Household household, BudgetMonth starts)
    {
        ArgumentNullException.ThrowIfNull(household);
        return new Budget
        {
            Starts = starts,
            Income = new Income
            {
                Paychecks = [.. household.People.Where(IsAdult).Select(Paycheck)],
                Deductions = Deductions(),
            },
            Housing = new Housing
            {
                Kind = HousingKind.Rent,

                // Near the Census Bureau's American Community Survey median gross rent.
                Payment = Line("Rent", 1400m, PaymentFrequency.Monthly),
            },
            FixedExpenses = FixedExpenses(),
            VariableExpenses = VariableExpenses(),
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets whether a household member is an adult who is likely to earn a paycheck: the person or their spouse.
    /// </summary>
    /// <param name="person">The household member.</param>
    /// <returns><see langword="true"/> for the person and their spouse.</returns>
    private static bool IsAdult(Person person)
    {
        return person.Role is HouseholdRole.Self or HouseholdRole.Spouse;
    }

    /// <summary>
    /// Gets a starting paycheck for an earner.
    /// </summary>
    /// <param name="earner">The earner.</param>
    /// <returns>The paycheck.</returns>
    private static Paycheck Paycheck(Person earner)
    {
        return new Paycheck
        {
            Earner = earner.Name,
            GrossPay = new Money(GrossPayEveryTwoWeeks),
            Frequency = PaymentFrequency.EveryTwoWeeks,
        };
    }

    /// <summary>
    /// Gets the starting deductions from gross pay.
    /// </summary>
    /// <returns>The deductions.</returns>
    private static ImmutableArray<Deduction> Deductions()
    {
        return
        [

            // Federal, state and local together, as one effective rate until Vista works out taxes. A single earner
            // near the median pays roughly 8 percent federal after the standard deduction, and states and cities
            // add around 4.
            Deduction("Income tax", DeductionKind.Tax, 12m),

            // The employee's share set by law: 6.2 percent Social Security and 1.45 percent Medicare.
            Deduction("FICA", DeductionKind.Tax, 7.65m),

            // A common contribution, enough to receive a typical employer match.
            Deduction("401(k)", DeductionKind.Savings, 6m),

            // A starting habit: a twentieth of gross pay to a high-yield savings account.
            Deduction("High-yield savings", DeductionKind.Savings, 5m),
        ];
    }

    /// <summary>
    /// Gets a renter's starting fixed expenses, apart from rent. Lines many renters do not have start at zero, so the
    /// wizard shows them and the person enters their own.
    /// </summary>
    /// <returns>The expenses.</returns>
    private static ImmutableArray<BudgetLine> FixedExpenses()
    {
        return
        [

            // Near the National Association of Insurance Commissioners' average renters premium.
            Line("Renters insurance", 180m, PaymentFrequency.Yearly),

            // Below the Energy Information Administration's average residential bill, since an apartment is smaller.
            Line("Electricity", 130m, PaymentFrequency.Monthly),
            Line("Natural gas", 60m, PaymentFrequency.Monthly),
            Line("Water and sewer", 50m, PaymentFrequency.Monthly),
            Line("Internet", 75m, PaymentFrequency.Monthly),
            Line("Phone", 70m, PaymentFrequency.Monthly),

            // A six-month policy, as many insurers bill it.
            Line("Car insurance", 900m, PaymentFrequency.TwiceAYear),
            Line("Car payment", 0m, PaymentFrequency.Monthly),
            Line("Student loan", 0m, PaymentFrequency.Monthly),
            Line("Gym", 0m, PaymentFrequency.Monthly),
        ];
    }

    /// <summary>
    /// Gets a renter's starting variable expenses.
    /// </summary>
    /// <returns>The expenses.</returns>
    private static ImmutableArray<BudgetLine> VariableExpenses()
    {
        return
        [

            // Near the Department of Agriculture's moderate-cost food plan for one adult.
            Line("Groceries", 400m, PaymentFrequency.Monthly),
            Line("Dining out", 200m, PaymentFrequency.Monthly),
            Line("Fuel", 150m, PaymentFrequency.Monthly),
            Line("Clothing", 80m, PaymentFrequency.Monthly),
            Line("Personal care", 50m, PaymentFrequency.Monthly),
            Line("Miscellaneous", 150m, PaymentFrequency.Monthly),
        ];
    }

    /// <summary>
    /// Gets a deduction.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="kind">What it is for.</param>
    /// <param name="percent">Its rate, as a percentage of gross pay.</param>
    /// <returns>The deduction.</returns>
    private static Deduction Deduction(string name, DeductionKind kind, decimal percent)
    {
        return new Deduction { Name = new LineName(name), Kind = kind, Rate = new Percentage(percent) };
    }

    /// <summary>
    /// Gets a budget line.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One payment, in dollars.</param>
    /// <param name="frequency">How often it comes due.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars, PaymentFrequency frequency)
    {
        return new BudgetLine { Name = new LineName(name), Amount = new Money(dollars), Frequency = frequency };
    }

    #endregion Private Methods
}
