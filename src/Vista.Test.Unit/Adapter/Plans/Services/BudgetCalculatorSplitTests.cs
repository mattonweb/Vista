namespace Vista.Test.Unit.Adapter.Plans.Services;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying how the <see cref="BudgetCalculator"/> class divides pay after tax between
/// needs, wants and savings, for the 50-30-20 check. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetCalculatorSplitTests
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
    /// Unit test to verify that pay after tax is gross pay less the tax deductions alone.
    /// </summary>
    [TestMethod]
    public void Summarize_TaxSavingsAndBenefit_TakesOnlyTaxFromAfterTaxPay()
    {
        // Arrange (Given)
        Budget budget = Sample(1500m, Necessity.Need);

        // Act (When)
        SpendingSplit split = this._calculator!.Summarize(budget).Split;

        // Assert (Then)
        Assert.AreEqual(
            new Money(4500m),
            split.AfterTaxPay.Monthly,
            "$5,000 of gross pay less $500 of income tax should leave $4,500 after tax.");
    }

    /// <summary>
    /// Unit test to verify that needs are housing, the expenses marked as needs and the benefit deductions; wants are
    /// the expenses marked as wants; and savings are the rest of pay after tax.
    /// </summary>
    [TestMethod]
    public void Summarize_NeedsAndWants_SplitsAfterTaxPay()
    {
        // Arrange (Given)
        Budget budget = Sample(1500m, Necessity.Need);

        // Act (When)
        SpendingSplit split = this._calculator!.Summarize(budget).Split;

        // Assert (Then)
        Assert.AreEqual(
            new Money(2100m),
            split.Needs.Amount.Monthly,
            "Needs should be $1,500 rent, $100 internet, $400 groceries and the $100 premium.");
        Assert.AreEqual(
            new Percentage(46.7m),
            split.Needs.Share,
            "$2,100 of $4,500 should be 46.7% of pay after tax.");
        Assert.AreEqual(
            new Money(350m),
            split.Wants.Amount.Monthly,
            "Wants should be the $50 gym and $300 of dining out.");
        Assert.AreEqual(
            new Money(2050m),
            split.Savings.Amount.Monthly,
            "Savings should be the $250 401(k) and the $1,800 left over.");
        Assert.AreEqual(
            new Percentage(45.6m),
            split.Savings.Share,
            "$2,050 of $4,500 should be 45.6% of pay after tax.");
    }

    /// <summary>
    /// Unit test to verify that housing is counted as a need whatever its line holds.
    /// </summary>
    [TestMethod]
    public void Summarize_HousingMarkedAsWant_CountsAsNeed()
    {
        // Arrange (Given)
        Budget budget = Sample(1500m, Necessity.Want);

        // Act (When)
        SpendingSplit split = this._calculator!.Summarize(budget).Split;

        // Assert (Then)
        Assert.AreEqual(
            new Money(2100m),
            split.Needs.Amount.Monthly,
            "The rent should count as a need even when its line says want.");
    }

    /// <summary>
    /// Unit test to verify that when needs and wants take more than pay after tax, savings are less than zero and have
    /// no share.
    /// </summary>
    [TestMethod]
    public void Summarize_NeedsAndWantsPastAfterTaxPay_GivesSavingsNoShare()
    {
        // Arrange (Given)
        Budget budget = Sample(4500m, Necessity.Need);

        // Act (When)
        SpendingSplit split = this._calculator!.Summarize(budget).Split;

        // Assert (Then)
        Assert.AreEqual(
            new Money(-950m),
            split.Savings.Amount.Monthly,
            "$4,500 after tax less $5,100 of needs and $350 of wants should leave savings $950 below zero.");
        Assert.IsNull(
            split.Savings.Share,
            "Savings below zero should have no share.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented budget: Alex's $5,000 a month less 10 percent income tax, a 5 percent 401(k) and a $100
    /// premium; the given rent; internet and a gym as fixed expenses; groceries and dining out as variable ones.
    /// </summary>
    /// <param name="rent">A month's rent.</param>
    /// <param name="rentNecessity">What the rent's line holds as need or want.</param>
    /// <returns>The budget.</returns>
    private static Budget Sample(decimal rent, Necessity rentNecessity)
    {
        return new Budget
        {
            Starts = new BudgetMonth(2027, 1),
            Income = new Income
            {
                Paychecks =
                [
                    new Paycheck
                    {
                        Earner = new PersonName("Alex"),
                        GrossPay = new Money(5000m),
                        Frequency = PaymentFrequency.Monthly,
                    },
                ],
                Deductions =
                [
                    new Deduction
                    {
                        Name = new LineName("Income tax"),
                        Kind = DeductionKind.Tax,
                        Rate = new Percentage(10m),
                    },
                    new Deduction
                    {
                        Name = new LineName("401(k)"),
                        Kind = DeductionKind.Savings,
                        Rate = new Percentage(5m),
                    },
                ],
                FixedDeductions =
                [
                    new FixedDeduction
                    {
                        Name = new LineName("Health insurance"),
                        Kind = DeductionKind.Benefit,
                        Amount = new Money(100m),
                        Frequency = PaymentFrequency.Monthly,
                    },
                ],
            },
            Housing = new Housing { Kind = HousingKind.Rent, Payment = Line("Rent", rent, rentNecessity) },
            FixedExpenses = [Line("Internet", 100m, Necessity.Need), Line("Gym", 50m, Necessity.Want)],
            VariableExpenses = [Line("Groceries", 400m, Necessity.Need), Line("Dining out", 300m, Necessity.Want)],
        };
    }

    /// <summary>
    /// Gets a monthly budget line.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One month's payment.</param>
    /// <param name="necessity">Whether it is a need or a want.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars, Necessity necessity)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = PaymentFrequency.Monthly,
            Necessity = necessity,
        };
    }

    #endregion Private Methods
}
