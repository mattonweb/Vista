namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System.Collections.Immutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ReportViewModel"/> class, on summaries the plans
/// adapter's own calculator works out. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class ReportViewModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the headline gives what is left over each month, with take-home pay, expenses and
    /// what is saved from pay beside it.
    /// </summary>
    [TestMethod]
    public void Headline_MoneyLeftOver_GivesLeftOverAndSavedFromPay()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(1000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.AreEqual(
            "Left over each month",
            report.LeftOverLabel,
            "A budget with money to spare should say what is left over.");
        Assert.AreEqual(
            "$2,990.00",
            report.LeftOver,
            "Take-home pay of $4,290 less $1,300 of expenses should leave $2,990.");
        Assert.AreEqual(
            "$260.00",
            report.SavedFromPay,
            "The 5 percent 401(k) should count as saved; the tax and the premium should not.");
    }

    /// <summary>
    /// Unit test to verify that a budget that falls short says so, with the shortfall as a positive amount.
    /// </summary>
    [TestMethod]
    public void Headline_ExpensesAboveTakeHomePay_SaysShort()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(5000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.AreEqual(
            "Short each month",
            report.LeftOverLabel,
            "A budget whose expenses exceed take-home pay should say it falls short.");
        Assert.AreEqual(
            "$1,010.00",
            report.LeftOver,
            "$5,300 of expenses against $4,290 of take-home pay should be $1,010 short.");
        Assert.IsTrue(
            report.IsShort,
            "The report should know the budget falls short.");
    }

    /// <summary>
    /// Unit test to verify that each card's note gives its share, its count of lines and its largest line.
    /// </summary>
    [TestMethod]
    public void Notes_SampleBudget_GiveSharesCountsAndLargestLine()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(1000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.AreEqual(
            "82.5% of $5,200.00 gross pay",
            report.IncomeNote,
            "$4,290 of $5,200 should be 82.5% of gross pay.");
        Assert.AreEqual(
            "76.9% of expenses · 1 line · largest is Rent",
            report.FixedNote,
            "Rent alone should be the fixed expenses, at $1,000 of $1,300.");
        Assert.AreEqual(
            "$300.00",
            report.VariableTotal,
            "Groceries should be the variable expenses' total.");
    }

    /// <summary>
    /// Unit test to verify that with every month alike, no month is named the tightest.
    /// </summary>
    [TestMethod]
    public void TightestMonth_NoDueMonths_IsHidden()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(1000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.IsFalse(
            report.IsTightestMonthShown,
            "No month should be named when every month is alike.");
    }

    /// <summary>
    /// Unit test to verify that the 50-30-20 check gives each part's share of pay after tax beside the guide's, and
    /// says the savings include what is left over.
    /// </summary>
    [TestMethod]
    public void Split_MoneyLeftOver_GivesSharesBesideTheGuide()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(1000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.HasCount(
            3,
            report.Split,
            "The check should have needs, wants and savings.");
        Assert.AreEqual(
            "$1,430.00",
            report.Split[0].Amount,
            "Needs should be $1,000 rent, $300 groceries and the $130 premium.");
        Assert.AreEqual(
            "30.6%",
            report.Split[0].Share,
            "$1,430 of $4,680 after tax should be 30.6%.");
        Assert.AreEqual(
            "guide 50%",
            report.Split[0].Guide,
            "The guide's share for needs should be half.");
        Assert.AreEqual(
            "69.4%",
            report.Split[2].Share,
            "The $260 401(k) and the $2,990 left over should be 69.4% of pay after tax.");
        Assert.AreEqual(
            "Shares of $4,680.00 a month after tax. Savings include the $2,990.00 left over.",
            report.SplitNote,
            "The note should say what the shares are of and what the savings include.");
    }

    /// <summary>
    /// Unit test to verify that a budget that falls short fills the needs bar no further than full, gives savings no
    /// share, and says what the savings are less.
    /// </summary>
    [TestMethod]
    public void Split_ExpensesAboveTakeHomePay_HoldsBarAndSaysShort()
    {
        // Arrange (Given)
        BudgetSummary summary = Summarize(5000m);

        // Act (When)
        ReportViewModel report = new ReportViewModel(summary);

        // Assert (Then)
        Assert.AreEqual(
            "116.0%",
            report.Split[0].Share,
            "$5,430 of needs against $4,680 after tax should be 116.0%.");
        Assert.AreEqual(
            100d,
            report.Split[0].Bar,
            "The needs bar should fill no further than full.");
        Assert.AreEqual(
            string.Empty,
            report.Split[2].Share,
            "Savings below zero should show no share.");
        Assert.AreEqual(
            "Shares of $4,680.00 a month after tax. Savings are less the $1,010.00 the budget is short.",
            report.SplitNote,
            "The note should say the shortfall comes out of savings.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Summarizes an invented budget: $2,400 every two weeks less 10 percent income tax, a 5 percent 401(k) and a $60
    /// premium every two weeks, the given rent, and $300 a month of groceries.
    /// </summary>
    /// <param name="rent">A month's rent.</param>
    /// <returns>The summary.</returns>
    private static BudgetSummary Summarize(decimal rent)
    {
        Budget budget = new Budget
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
                    new Deduction { Name = new LineName("Income tax"), Kind = DeductionKind.Tax, Rate = new Percentage(10m) },
                    new Deduction { Name = new LineName("401(k)"), Kind = DeductionKind.Savings, Rate = new Percentage(5m) },
                ],
                FixedDeductions =
                [
                    new FixedDeduction
                    {
                        Name = new LineName("Health insurance"),
                        Kind = DeductionKind.Benefit,
                        Amount = new Money(60m),
                        Frequency = PaymentFrequency.EveryTwoWeeks,
                    },
                ],
            },
            Housing = new Housing { Kind = HousingKind.Rent, Payment = Line("Rent", rent) },
            FixedExpenses = ImmutableArray<BudgetLine>.Empty,
            VariableExpenses = [Line("Groceries", 300m)],
        };
        return new BudgetCalculator().Summarize(budget);
    }

    /// <summary>
    /// Gets a monthly budget line.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="dollars">One month's payment.</param>
    /// <returns>The line.</returns>
    private static BudgetLine Line(string name, decimal dollars)
    {
        return new BudgetLine
        {
            Name = new LineName(name),
            Amount = new Money(dollars),
            Frequency = PaymentFrequency.Monthly,
            Necessity = Necessity.Need,
        };
    }

    #endregion Private Methods
}
