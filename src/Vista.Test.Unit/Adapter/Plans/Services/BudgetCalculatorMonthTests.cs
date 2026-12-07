namespace Vista.Test.Unit.Adapter.Plans.Services;

using System.Collections.Immutable;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying the month-by-month figures of the <see cref="BudgetCalculator"/> class: bills
/// placed in the months they come due. Every figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetCalculatorMonthTests
{
    /// <summary>
    /// The month the sample budget starts in, so that its first year crosses into the next calendar year.
    /// </summary>
    private static readonly BudgetMonth Starts = new BudgetMonth(2026, 11);

    private BudgetCalculator? _calculator;

    /// <summary>
    /// Creates the instance under test before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._calculator = new BudgetCalculator();
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the months run for a year from the month the budget starts, into the next year.
    /// </summary>
    [TestMethod]
    public void Summarize_StartsInNovember_GivesTwelveMonthsIntoNextYear()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.HasCount(
            12,
            summary.Months,
            "The month-by-month view should cover a year.");
        Assert.AreEqual(
            Starts,
            summary.Months[0].Month,
            "The first month should be the one the budget starts in.");
        Assert.AreEqual(
            new BudgetMonth(2027, 10),
            summary.Months[11].Month,
            "The last month should be October 2027.");
    }

    /// <summary>
    /// Unit test to verify that a twice-a-year bill due in March falls in full in March and September and nowhere
    /// else.
    /// </summary>
    [TestMethod]
    public void Summarize_TwiceAYearBillDueInMarch_FallsInMarchAndSeptember()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(1610m),
            summary.Months[4].Expenses,
            "March should carry the $600 bill on top of $1,010 of rent and spread costs.");
        Assert.AreEqual(
            new Money(1610m),
            summary.Months[10].Expenses,
            "September should carry the bill again, six months later.");
        Assert.AreEqual(
            new Money(1010m),
            summary.Months[5].Expenses,
            "April should carry only rent and the spread costs.");
    }

    /// <summary>
    /// Unit test to verify that a quarterly bill falls every three months counted from its due month, whichever year.
    /// </summary>
    [TestMethod]
    public void Summarize_QuarterlyBillDueInFebruary_FallsEveryThreeMonths()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(1100m),
            summary.Months[0].Expenses,
            "November is three quarters after February, so it should carry the $90 bill.");
        Assert.AreEqual(
            new Money(1100m),
            summary.Months[3].Expenses,
            "February should carry the $90 bill.");
        Assert.AreEqual(
            new Money(1010m),
            summary.Months[2].Expenses,
            "January should not carry it.");
    }

    /// <summary>
    /// Unit test to verify that placing bills in their months moves money between months but never changes the year's
    /// total.
    /// </summary>
    [TestMethod]
    public void Summarize_BillsWithDueMonths_AddUpToTheYearsExpenses()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);
        decimal months = summary.Months.Sum(month => month.Expenses.Dollars);

        // Assert (Then)
        Assert.AreEqual(
            summary.ExpenseTotal.Yearly.Dollars,
            months,
            "The twelve months together should be the year's expenses.");
    }

    /// <summary>
    /// Unit test to verify that when two months tie for the least left over, the earlier is named the tightest.
    /// </summary>
    [TestMethod]
    public void Summarize_MarchAndSeptemberTie_NamesMarchTightest()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new BudgetMonth(2027, 3),
            summary.TightestMonth.Month,
            "March should be named, being earlier than September.");
        Assert.AreEqual(
            new Money(990m),
            summary.TightestMonth.Difference,
            "March should leave $2,600 less $1,610.");
        Assert.IsTrue(
            summary.HasDueMonths,
            "The budget has bills with due months.");
    }

    /// <summary>
    /// Unit test to verify that a due month on a monthly bill is ignored, so the months stay alike.
    /// </summary>
    [TestMethod]
    public void Summarize_DueMonthOnMonthlyBill_IsIgnored()
    {
        // Arrange (Given)
        BudgetLine phone = new BudgetLine
        {
            Name = new LineName("Phone"),
            Amount = new Money(70m),
            Frequency = PaymentFrequency.Monthly,
            Necessity = Necessity.Need,
            DueMonth = new MonthOfYear(5),
        };
        Budget budget = BudgetWith([phone]);

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.IsFalse(
            summary.HasDueMonths,
            "A monthly bill should not count as having a due month.");
        Assert.AreEqual(
            1,
            summary.Months.Select(month => month.Expenses).Distinct().Count(),
            "Every month should be alike.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented budget starting in November 2026: $2,600 a month of pay with no deductions, $1,000 rent, car
    /// insurance of $600 twice a year due in March, water of $90 a quarter due in February, renters insurance of $120
    /// a year spread evenly, and gifts of $480 a year due in December.
    /// </summary>
    /// <returns>The budget.</returns>
    private static Budget Sample()
    {
        return BudgetWith(
        [
            Line("Car insurance", 600m, PaymentFrequency.TwiceAYear, new MonthOfYear(3)),
            Line("Water", 90m, PaymentFrequency.Quarterly, new MonthOfYear(2)),
            Line("Renters insurance", 120m, PaymentFrequency.Yearly, null),
            Line("Gifts", 480m, PaymentFrequency.Yearly, new MonthOfYear(12)),
        ]);
    }

    /// <summary>
    /// Gets an invented budget starting in November 2026 with $2,600 a month of pay, $1,000 rent, and the given fixed
    /// expenses.
    /// </summary>
    /// <param name="fixedExpenses">The fixed expenses.</param>
    /// <returns>The budget.</returns>
    private static Budget BudgetWith(ImmutableArray<BudgetLine> fixedExpenses)
    {
        return new Budget
        {
            Starts = Starts,
            Income = new Income
            {
                Paychecks =
                [
                    new Paycheck
                    {
                        Earner = new PersonName("Alex"),
                        GrossPay = new Money(2600m),
                        Frequency = PaymentFrequency.Monthly,
                    },
                ],
                Deductions = [],
                FixedDeductions = [],
            },
            Housing = new Housing
            {
                Kind = HousingKind.Rent,
                Payment = Line("Rent", 1000m, PaymentFrequency.Monthly, null),
            },
            FixedExpenses = fixedExpenses,
            VariableExpenses = [],
        };
    }

    /// <summary>
    /// Gets a budget line.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One payment.</param>
    /// <param name="frequency">How often it comes due.</param>
    /// <param name="due">A month it comes due; <see langword="null"/> to spread it evenly.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars, PaymentFrequency frequency, MonthOfYear? due)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = frequency,
            Necessity = Necessity.Need,
            DueMonth = due,
        };
    }

    #endregion Private Methods
}
