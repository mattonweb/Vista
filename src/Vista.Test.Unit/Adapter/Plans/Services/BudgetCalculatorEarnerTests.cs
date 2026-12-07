namespace Vista.Test.Unit.Adapter.Plans.Services;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying how the <see cref="BudgetCalculator"/> class takes a deduction from one earner's
/// paychecks alone. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetCalculatorEarnerTests
{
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
    /// Unit test to verify that a deduction from one earner is a share of that earner's gross pay alone.
    /// </summary>
    [TestMethod]
    public void Summarize_DeductionsFromEachEarner_TakeShareOfTheirOwnPay()
    {
        // Arrange (Given)
        Budget budget = Sample(new PersonName("Sam"));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(312m),
            summary.Deductions[1].Amount.Monthly,
            "Six percent of Alex's $5,200 a month should be $312.");
        Assert.AreEqual(
            new Money(120m),
            summary.Deductions[2].Amount.Monthly,
            "Four percent of Sam's $3,000 a month should be $120.");
        Assert.AreEqual(
            new Money(6948m),
            summary.TakeHomePay.Monthly,
            "Take-home pay should be $8,200 less $820 of tax and $432 of 401(k).");
    }

    /// <summary>
    /// Unit test to verify that a deduction from one earner still shows its share of the household's gross pay, as
    /// every other deduction does.
    /// </summary>
    [TestMethod]
    public void Summarize_DeductionFromOneEarner_ShowsShareOfAllGrossPay()
    {
        // Arrange (Given)
        Budget budget = Sample(new PersonName("Sam"));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Percentage(3.8m),
            summary.Deductions[1].Share,
            "$312 of $8,200 a month should show as 3.8% of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that each paycheck has a line of its own, named for its earner, with its share of all
    /// gross pay.
    /// </summary>
    [TestMethod]
    public void Summarize_TwoPaychecks_GivesALineForEach()
    {
        // Arrange (Given)
        Budget budget = Sample(new PersonName("Sam"));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new LineName("Sam's pay"),
            summary.Paychecks[1].Name,
            "The second paycheck should be named for Sam.");
        Assert.AreEqual(
            new Money(3000m),
            summary.Paychecks[1].Amount.Monthly,
            "Sam's paycheck should be $3,000 a month.");
        Assert.AreEqual(
            new Percentage(36.6m),
            summary.Paychecks[1].Share,
            "$3,000 of $8,200 should be 36.6% of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that a deduction from a person with no paycheck takes nothing.
    /// </summary>
    [TestMethod]
    public void Summarize_DeductionFromPersonWithNoPaycheck_TakesNothing()
    {
        // Arrange (Given)
        Budget budget = Sample(new PersonName("Jordan"));

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(0m),
            summary.Deductions[2].Amount.Monthly,
            "No paycheck of Jordan's should leave nothing to take.");
        Assert.AreEqual(
            new Money(7068m),
            summary.TakeHomePay.Monthly,
            "Take-home pay should be $8,200 less $820 of tax and Alex's $312.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented budget: Alex earns $2,400 every two weeks and Sam $3,000 a month; income tax is 10 percent of
    /// all pay, a 401(k) takes 6 percent of Alex's pay and another 4 percent of the given earner's.
    /// </summary>
    /// <param name="secondEarner">The earner the second 401(k) is taken from.</param>
    /// <returns>The budget.</returns>
    private static Budget Sample(PersonName secondEarner)
    {
        return new Budget
        {
            Starts = new BudgetMonth(2027, 1),
            Income = new Income
            {
                Paychecks =
                [
                    PaycheckFor("Alex", 2400m, PaymentFrequency.EveryTwoWeeks),
                    PaycheckFor("Sam", 3000m, PaymentFrequency.Monthly),
                ],
                Deductions =
                [
                    DeductionFrom("Income tax", 10m, null),
                    DeductionFrom("Alex's 401(k)", 6m, new PersonName("Alex")),
                    DeductionFrom("Second 401(k)", 4m, secondEarner),
                ],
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
            FixedExpenses = [],
            VariableExpenses = [],
        };
    }

    /// <summary>
    /// Gets a paycheck.
    /// </summary>
    /// <param name="earner">Who earns it.</param>
    /// <param name="dollars">Its gross pay.</param>
    /// <param name="frequency">How often it arrives.</param>
    /// <returns>The paycheck.</returns>
    private static Paycheck PaycheckFor(string earner, decimal dollars, PaymentFrequency frequency)
    {
        return new Paycheck
        {
            Earner = new PersonName(earner),
            GrossPay = new Money(dollars),
            Frequency = frequency,
        };
    }

    /// <summary>
    /// Gets a deduction, counted as savings.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="percent">Its rate.</param>
    /// <param name="earner">Whose pay it is taken from; <see langword="null"/> for all pay.</param>
    /// <returns>The deduction.</returns>
    private static Deduction DeductionFrom(string name, decimal percent, PersonName? earner)
    {
        return new Deduction
        {
            Name = new LineName(name),
            Kind = DeductionKind.Savings,
            Rate = new Percentage(percent),
            Earner = earner,
        };
    }

    #endregion Private Methods
}
