namespace Vista.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using System.Linq;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Gives the budget a new plan starts from. The figures are round, approximate US amounts in today's dollars. They
/// are starting points for the person to change, not advice. Where a comment names a publication, the figure was
/// checked against its latest edition on 2026-12-10, and the comment gives the edition; the other figures are
/// typical amounts with no single publication behind them.
/// </summary>
internal sealed class StarterBudgets : IStarterBudgets
{
    /// <summary>
    /// Gross pay every two weeks: about $63,700 a year, near the Bureau of Labor Statistics' median usual weekly
    /// earnings of a full-time wage and salary worker ($1,232 in the third quarter of 2026). Every two weeks is the
    /// most common US pay period.
    /// </summary>
    private const decimal GrossPayEveryTwoWeeks = 2450m;

    /// <summary>
    /// The worker's share of a health insurance premium for single coverage, every two weeks: about $1,660 a year,
    /// near the Kaiser Family Foundation's 2026 Employer Health Benefits Survey average of $1,672.
    /// </summary>
    private const decimal SingleCoverageEveryTwoWeeks = 64m;

    /// <summary>
    /// The worker's share of a health insurance premium for family coverage, every two weeks: about $7,460 a year,
    /// near the same survey's average of $7,471.
    /// </summary>
    private const decimal FamilyCoverageEveryTwoWeeks = 287m;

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
                FixedDeductions = [HealthInsurance(household)],
            },
            Housing = new Housing
            {
                Kind = HousingKind.Rent,

                // The Census Bureau's American Community Survey put the median gross rent at $1,487 a month in 2024.
                // Gross rent includes utilities, which this budget lists apart, so rent here is that median less the
                // electricity, natural gas and water lines below.
                Payment = Line("Rent", 1250m, PaymentFrequency.Monthly, Necessity.Need),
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
    /// Gets the starting health insurance premium taken from pay: single coverage for a household of one, family
    /// coverage for a household with a spouse or children. It comes out of every paycheck, so it starts at the
    /// starting paycheck's frequency.
    /// </summary>
    /// <param name="household">The household.</param>
    /// <returns>The deduction.</returns>
    private static FixedDeduction HealthInsurance(Household household)
    {
        bool single = household.People.All(person => person.Role == HouseholdRole.Self);
        return new FixedDeduction
        {
            Name = new LineName("Health insurance"),
            Kind = DeductionKind.Benefit,
            Amount = new Money(single ? SingleCoverageEveryTwoWeeks : FamilyCoverageEveryTwoWeeks),
            Frequency = PaymentFrequency.EveryTwoWeeks,
        };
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

            // The National Association of Insurance Commissioners' average renters premium, $180 a year. That is the
            // latest it has published, for 2017.
            Line("Renters insurance", 180m, PaymentFrequency.Yearly, Necessity.Need),

            // Below the Energy Information Administration's average residential bill ($144 a month in 2024), since
            // an apartment is smaller.
            Line("Electricity", 130m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Natural gas", 60m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Water and sewer", 50m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Internet", 75m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Phone", 70m, PaymentFrequency.Monthly, Necessity.Need),

            // A six-month policy, as many insurers bill it.
            Line("Car insurance", 900m, PaymentFrequency.TwiceAYear, Necessity.Need),
            Line("Car payment", 0m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Student loan", 0m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Gym", 0m, PaymentFrequency.Monthly, Necessity.Want),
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

            // Near the Department of Agriculture's moderate-cost food plan for one adult aged 20 to 50: about $340 to
            // $400 a month in 2026, before the 20 percent the department adds for a person who lives alone.
            Line("Groceries", 400m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Dining out", 200m, PaymentFrequency.Monthly, Necessity.Want),
            Line("Fuel", 150m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Clothing", 80m, PaymentFrequency.Monthly, Necessity.Need),
            Line("Personal care", 50m, PaymentFrequency.Monthly, Necessity.Need),

            // Cleaning products, paper goods and the like. Below the Bureau of Labor Statistics' household average
            // for housekeeping supplies ($844 a year in 2025), since the average household has more than one person.
            Line("Household supplies", 50m, PaymentFrequency.Monthly, Necessity.Need),

            // Copays, prescriptions and what insurance does not cover. The Centers for Medicare and Medicaid Services
            // put out-of-pocket health spending near $1,630 a person in 2024; a young, healthy adult spends less.
            Line("Medical (out of pocket)", 50m, PaymentFrequency.Monthly, Necessity.Need),

            // Below the Bureau of Labor Statistics' household average for entertainment ($4,084 a year in 2025),
            // which includes pets and hobbies a renter starting out may not have.
            Line("Entertainment", 100m, PaymentFrequency.Monthly, Necessity.Want),

            // Birthdays and holidays as one yearly sum, due in December, when most of it is spent. The National
            // Retail Federation's 2025 holiday survey put planned spending near $890 a person, food and decorations
            // included, so gifts alone come to less.
            DueLine("Gifts", 600m, PaymentFrequency.Yearly, new MonthOfYear(12), Necessity.Want),

            // A personal choice, so it starts at zero for the person to enter their own.
            Line("Giving", 0m, PaymentFrequency.Monthly, Necessity.Want),
            Line("Miscellaneous", 150m, PaymentFrequency.Monthly, Necessity.Want),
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
    /// <param name="necessity">Whether it is a need or a want.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars, PaymentFrequency frequency, Necessity necessity)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = frequency,
            Necessity = necessity,
        };
    }

    /// <summary>
    /// Gets a budget line that comes due in a particular month.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One payment, in dollars.</param>
    /// <param name="frequency">How often it comes due: quarterly, twice a year or yearly.</param>
    /// <param name="due">A month it comes due.</param>
    /// <param name="necessity">Whether it is a need or a want.</param>
    /// <returns>The line.</returns>
    private static BudgetLine DueLine(
        string name,
        decimal dollars,
        PaymentFrequency frequency,
        MonthOfYear due,
        Necessity necessity)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = frequency,
            DueMonth = due,
            Necessity = necessity,
        };
    }

    #endregion Private Methods
}
