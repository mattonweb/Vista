namespace Vista.Test.Unit.Adapter.Plans.Services;

using System.Collections.Immutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying how the <see cref="BudgetCalculator"/> class counts an expense that starts or ends
/// within the budget's first twelve months: only in the months it is paid. Every figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetCalculatorPaidMonthsTests
{
    /// <summary>
    /// The month the sample budget starts in, so that its first year runs from November 2026 to October 2027.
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
    /// Unit test to verify that a loan paid off in January counts for November, December and January only.
    /// </summary>
    [TestMethod]
    public void Summarize_LoanEndsInJanuary_CountsThreeMonths()
    {
        // Arrange (Given)
        BudgetLine loan = Loan(null, new BudgetMonth(2027, 1));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(BudgetWith(loan));

        // Assert (Then)
        Assert.AreEqual(
            new Money(900m),
            summary.FixedExpenses[0].Amount.Yearly,
            "Three payments of $300 should fall in the first year.");
        Assert.AreEqual(
            new Money(1300m),
            summary.Months[2].Expenses,
            "January should hold rent and the last payment.");
        Assert.AreEqual(
            new Money(1000m),
            summary.Months[3].Expenses,
            "February should hold rent alone.");
        Assert.AreEqual(
            new BudgetMonth(2027, 1),
            summary.FixedExpenses[0].LastMonth,
            "The summary line should name the last month.");
        Assert.IsTrue(
            summary.MonthsDiffer,
            "A loan that ends within the year should make the months differ.");
    }

    /// <summary>
    /// Unit test to verify that a loan whose payments begin in March counts from March to October.
    /// </summary>
    [TestMethod]
    public void Summarize_LoanStartsInMarch_CountsEightMonths()
    {
        // Arrange (Given)
        BudgetLine loan = Loan(new BudgetMonth(2027, 3), null);

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(BudgetWith(loan));

        // Assert (Then)
        Assert.AreEqual(
            new Money(2400m),
            summary.FixedExpenses[0].Amount.Yearly,
            "Eight payments of $300 should fall in the first year.");
        Assert.AreEqual(
            new Money(200m),
            summary.FixedExpenses[0].Amount.Monthly,
            "A month's worth should be a twelfth of the first year's.");
        Assert.AreEqual(
            new BudgetMonth(2027, 3),
            summary.FixedExpenses[0].FirstMonth,
            "The summary line should name the first month.");
    }

    /// <summary>
    /// Unit test to verify that a first month before the budget starts counts the whole year and is not reported.
    /// </summary>
    [TestMethod]
    public void Summarize_FirstMonthBeforeBudget_CountsWholeYear()
    {
        // Arrange (Given)
        BudgetLine loan = Loan(new BudgetMonth(2025, 6), new BudgetMonth(2029, 5));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(BudgetWith(loan));

        // Assert (Then)
        Assert.AreEqual(
            new Money(3600m),
            summary.FixedExpenses[0].Amount.Yearly,
            "Twelve payments of $300 should fall in the first year.");
        Assert.IsNull(
            summary.FixedExpenses[0].FirstMonth,
            "A first month before the budget starts should not be reported.");
        Assert.IsFalse(
            summary.MonthsDiffer,
            "A loan paid all year should leave the months alike.");
    }

    /// <summary>
    /// Unit test to verify that a yearly bill due in a month after its last month costs nothing in the year.
    /// </summary>
    [TestMethod]
    public void Summarize_YearlyBillDueAfterItEnds_CostsNothing()
    {
        // Arrange (Given)
        BudgetLine membership = new BudgetLine
        {
            Name = new LineName("Membership"),
            Amount = new Money(480m),
            Frequency = PaymentFrequency.Yearly,
            DueMonth = new MonthOfYear(12),
            LastMonth = new BudgetMonth(2026, 11),
            Necessity = Necessity.Want,
        };

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(BudgetWith(membership));

        // Assert (Then)
        Assert.AreEqual(
            new Money(0m),
            summary.FixedExpenses[0].Amount.Yearly,
            "A bill that ends before it comes due should cost nothing.");
        Assert.AreEqual(
            new Money(12000m),
            summary.ExpenseTotal.Yearly,
            "The year's expenses should be rent alone.");
    }

    /// <summary>
    /// Unit test to verify that a line whose last month comes before its first is never paid.
    /// </summary>
    [TestMethod]
    public void Summarize_LastMonthBeforeFirst_IsNeverPaid()
    {
        // Arrange (Given)
        BudgetLine loan = Loan(new BudgetMonth(2027, 5), new BudgetMonth(2027, 2));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(BudgetWith(loan));

        // Assert (Then)
        Assert.AreEqual(
            new Money(0m),
            summary.FixedExpenses[0].Amount.Yearly,
            "A line that ends before it starts should never be paid.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented car payment of $300 a month.
    /// </summary>
    /// <param name="first">The first month it is paid; <see langword="null"/> for one already being paid.</param>
    /// <param name="last">The last month it is paid; <see langword="null"/> for one with no end.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Loan(BudgetMonth? first, BudgetMonth? last)
    {
        return new BudgetLine
        {
            Name = new LineName("Car payment"),
            Amount = new Money(300m),
            Frequency = PaymentFrequency.Monthly,
            Necessity = Necessity.Need,
            FirstMonth = first,
            LastMonth = last,
        };
    }

    /// <summary>
    /// Gets an invented budget starting in November 2026 with $2,600 a month of pay, $1,000 rent, and one other fixed
    /// expense.
    /// </summary>
    /// <param name="expense">The fixed expense.</param>
    /// <returns>The budget.</returns>
    private static Budget BudgetWith(BudgetLine expense)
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
                Payment = new BudgetLine
                {
                    Name = new LineName("Rent"),
                    Amount = new Money(1000m),
                    Frequency = PaymentFrequency.Monthly,
                    Necessity = Necessity.Need,
                },
            },
            FixedExpenses = ImmutableArray.Create(expense),
            VariableExpenses = [],
        };
    }

    #endregion Private Methods
}
