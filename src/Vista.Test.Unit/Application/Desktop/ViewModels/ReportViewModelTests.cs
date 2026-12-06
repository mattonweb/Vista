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
        };
    }

    #endregion Private Methods
}
