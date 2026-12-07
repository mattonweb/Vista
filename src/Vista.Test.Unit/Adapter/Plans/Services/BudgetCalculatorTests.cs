namespace Vista.Test.Unit.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BudgetCalculator"/> class. Every figure is
/// invented.
/// </summary>
[TestClass]
public sealed class BudgetCalculatorTests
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
    /// Unit test to verify that a paycheck every two weeks counts 26 times a year, and a month's worth is a twelfth
    /// of that, not two paychecks.
    /// </summary>
    [TestMethod]
    public void Summarize_PaycheckEveryTwoWeeks_CountsTwentySixPaychecksAYear()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(62400m),
            summary.GrossPay.Yearly,
            "Twenty-six paychecks of $2,400 should be $62,400 a year.");
        Assert.AreEqual(
            new Money(5200m),
            summary.GrossPay.Monthly,
            "A month's gross pay should be a twelfth of the year's.");
    }

    /// <summary>
    /// Unit test to verify that each deduction is its rate of the combined gross pay, and take-home pay is what is
    /// left after all of them.
    /// </summary>
    [TestMethod]
    public void Summarize_DeductionRate_TakesShareOfGrossPay()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.HasCount(
            1,
            summary.Deductions,
            "The summary should hold one line for the one deduction.");
        Assert.AreEqual(
            new Money(520m),
            summary.Deductions[0].Amount.Monthly,
            "Ten percent of $5,200 a month should be $520.");
        Assert.AreEqual(
            new Money(4680m),
            summary.TakeHomePay.Monthly,
            "Take-home pay should be gross pay less the deduction.");
    }

    /// <summary>
    /// Unit test to verify that the fixed total includes the rent and spreads a yearly bill over twelve months, and
    /// that the difference is take-home pay less every expense.
    /// </summary>
    [TestMethod]
    public void Summarize_SampleBudget_TotalsExpensesAndDifference()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(1010m),
            summary.FixedTotal.Monthly,
            "The fixed total should be $1,000 rent and a $120 yearly bill as $10 a month.");
        Assert.AreEqual(
            new Money(300m),
            summary.VariableTotal.Monthly,
            "The variable total should be the one $300 monthly expense.");
        Assert.AreEqual(
            new Money(1310m),
            summary.ExpenseTotal.Monthly,
            "Every expense together should be the fixed and the variable totals.");
        Assert.AreEqual(
            new Money(3370m),
            summary.Difference.Monthly,
            "What is left over should be take-home pay less every expense.");
    }

    /// <summary>
    /// Unit test to verify that rent is given as a share of gross pay to a tenth of a percent.
    /// </summary>
    [TestMethod]
    public void Summarize_RentAndGrossPay_GivesHousingShareToATenth()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Percentage(19.2m),
            summary.HousingShareOfGrossPay,
            "$1,000 of $5,200 should be 19.2 percent.");
    }

    /// <summary>
    /// Unit test to verify that with no paychecks there is no share of gross pay to give, and the expenses show as a
    /// shortfall.
    /// </summary>
    [TestMethod]
    public void Summarize_NoPaychecks_GivesNoHousingShareAndAShortfall()
    {
        // Arrange (Given)
        Budget sample = Sample();
        Budget budget = new Budget
        {
            Starts = sample.Starts,
            Income = new Income
            {
                Paychecks = [],
                Deductions = sample.Income.Deductions,
                FixedDeductions = sample.Income.FixedDeductions,
            },
            Housing = sample.Housing,
            FixedExpenses = sample.FixedExpenses,
            VariableExpenses = sample.VariableExpenses,
        };

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.IsNull(
            summary.HousingShareOfGrossPay,
            "There should be no share of gross pay when there is no gross pay.");
        Assert.AreEqual(
            new Money(-1310m),
            summary.Difference.Monthly,
            "Every expense should show as a shortfall when there is no income.");
    }

    /// <summary>
    /// Unit test to verify that a weekly payment counts 52 times a year and that a month's worth is rounded to the
    /// cent.
    /// </summary>
    [TestMethod]
    public void Summarize_WeeklyExpense_RoundsMonthlyWorthToTheCent()
    {
        // Arrange (Given)
        Budget sample = Sample();
        Budget budget = new Budget
        {
            Starts = sample.Starts,
            Income = sample.Income,
            Housing = sample.Housing,
            FixedExpenses = [],
            VariableExpenses = [Line("Lunches", 100m, PaymentFrequency.Weekly)],
        };

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(5200m),
            summary.VariableTotal.Yearly,
            "Fifty-two payments of $100 should be $5,200 a year.");
        Assert.AreEqual(
            new Money(433.33m),
            summary.VariableTotal.Monthly,
            "A twelfth of $5,200 should be rounded to $433.33.");
    }

    /// <summary>
    /// Unit test to verify that a set-amount deduction is taken from take-home pay at its own frequency, whatever the
    /// gross pay.
    /// </summary>
    [TestMethod]
    public void Summarize_FixedDeduction_TakesSetAmountFromTakeHomePay()
    {
        // Arrange (Given)
        Budget sample = Sample();
        FixedDeduction premium = new FixedDeduction
        {
            Name = new LineName("Health insurance"),
            Kind = DeductionKind.Benefit,
            Amount = new Money(60m),
            Frequency = PaymentFrequency.EveryTwoWeeks,
        };
        Budget budget = WithFixedDeduction(sample, premium);

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(130m),
            summary.Deductions[1].Amount.Monthly,
            "Twenty-six deductions of $60 should be $1,560 a year, $130 a month.");
        Assert.AreEqual(
            new Money(4550m),
            summary.TakeHomePay.Monthly,
            "Take-home pay should be gross pay less the percentage and the set-amount deductions.");
        Assert.AreEqual(
            new Percentage(2.5m),
            summary.Deductions[1].Share,
            "$130 of $5,200 should be 2.5 percent of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that what is saved from pay counts savings deductions and not taxes.
    /// </summary>
    [TestMethod]
    public void Summarize_SavingsAndTax_CountsOnlySavingsAsSaved()
    {
        // Arrange (Given)
        FixedDeduction savings = new FixedDeduction
        {
            Name = new LineName("Savings"),
            Kind = DeductionKind.Savings,
            Amount = new Money(100m),
            Frequency = PaymentFrequency.Monthly,
        };
        Budget budget = WithFixedDeduction(Sample(), savings);

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(100m),
            summary.SavedFromPay.Monthly,
            "Only the $100 set aside should count as saved; the 10 percent income tax should not.");
    }

    /// <summary>
    /// Unit test to verify that each expense and each group of expenses is given as a share of every expense.
    /// </summary>
    [TestMethod]
    public void Summarize_SampleBudget_GivesSharesOfEveryExpense()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Percentage(76.3m),
            summary.Housing.Share,
            "$1,000 of $1,310 should be 76.3 percent.");
        Assert.AreEqual(
            new Percentage(22.9m),
            summary.VariableExpenses[0].Share,
            "$300 of $1,310 should be 22.9 percent.");
        Assert.AreEqual(
            new Percentage(77.1m),
            summary.FixedShareOfExpenses,
            "$1,010 of $1,310 should be 77.1 percent.");
        Assert.AreEqual(
            new Percentage(90m),
            summary.TakeHomeShareOfGrossPay,
            "Take-home pay after a 10 percent deduction should be 90 percent of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that when deductions take more than gross pay, take-home pay has no share, since a share is
    /// never negative.
    /// </summary>
    [TestMethod]
    public void Summarize_DeductionsAboveGrossPay_GivesNoTakeHomeShare()
    {
        // Arrange (Given)
        Budget sample = Sample();
        FixedDeduction premium = new FixedDeduction
        {
            Name = new LineName("Health insurance"),
            Kind = DeductionKind.Benefit,
            Amount = new Money(3000m),
            Frequency = PaymentFrequency.EveryTwoWeeks,
        };
        Budget budget = WithFixedDeduction(sample, premium);

        // Act (When)
        BudgetSummary summary = this._calculator!.Summarize(budget);

        // Assert (Then)
        Assert.IsNull(
            summary.TakeHomeShareOfGrossPay,
            "Negative take-home pay should have no share of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that a null budget is refused.
    /// </summary>
    [TestMethod]
    public void Summarize_NullBudget_ThrowsArgumentNullException()
    {
        // Arrange (Given)
        Budget? budget = null;
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            this._calculator!.Summarize(budget!);
        }
        catch (ArgumentNullException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "Summarize should throw ArgumentNullException when the budget is null.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented budget: $2,400 every two weeks less 10 percent, $1,000 rent, a $120 yearly bill and $300 a
    /// month of groceries.
    /// </summary>
    /// <returns>The budget.</returns>
    private static Budget Sample()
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
                        GrossPay = new Money(2400m),
                        Frequency = PaymentFrequency.EveryTwoWeeks,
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
                ],
                FixedDeductions = [],
            },
            Housing = new Housing { Kind = HousingKind.Rent, Payment = Line("Rent", 1000m, PaymentFrequency.Monthly) },
            FixedExpenses = ImmutableArray.Create(Line("Renters insurance", 120m, PaymentFrequency.Yearly)),
            VariableExpenses = ImmutableArray.Create(Line("Groceries", 300m, PaymentFrequency.Monthly)),
        };
    }

    /// <summary>
    /// Gets a copy of a budget with one set-amount deduction in place of any it had.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="deduction">The deduction.</param>
    /// <returns>The copy.</returns>
    private static Budget WithFixedDeduction(Budget budget, FixedDeduction deduction)
    {
        Income income = new Income
        {
            Paychecks = budget.Income.Paychecks,
            Deductions = budget.Income.Deductions,
            FixedDeductions = [deduction],
        };
        return new Budget
        {
            Starts = budget.Starts,
            Income = income,
            Housing = budget.Housing,
            FixedExpenses = budget.FixedExpenses,
            VariableExpenses = budget.VariableExpenses,
        };
    }

    /// <summary>
    /// Gets a budget line.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One payment.</param>
    /// <param name="frequency">How often it comes due.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars, PaymentFrequency frequency)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = frequency,
            Necessity = Necessity.Need,
        };
    }

    #endregion Private Methods
}
