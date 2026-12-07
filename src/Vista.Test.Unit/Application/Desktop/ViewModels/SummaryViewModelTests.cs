namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;
using Vista.Application.Desktop.DTOs;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SummaryViewModel"/> class, on summaries the plans
/// adapter's own calculator works out. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class SummaryViewModelTests
{
    private SummaryViewModel? _summary;

    /// <summary>
    /// Creates the instance under test before each test, from a budget of $2,400 every two weeks less 10 percent and
    /// a $60 premium every two weeks, $1,000 rent and $300 a month of groceries.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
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
                    new Deduction
                    {
                        Name = new LineName("Income tax"),
                        Kind = DeductionKind.Tax,
                        Rate = new Percentage(10m),
                    },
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
            Housing = new Housing { Kind = HousingKind.Rent, Payment = Line("Rent", 1000m) },
            FixedExpenses = [],
            VariableExpenses = [Line("Groceries", 300m)],
        };
        this._summary = new SummaryViewModel(new BudgetCalculator().Summarize(budget), null);
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that with no bill due in a particular month, the month-by-month view is hidden, and the
    /// tightest month is the first, named with what is left over.
    /// </summary>
    [TestMethod]
    public void MonthByMonth_NoDueMonths_IsHiddenAndNamesFirstMonth()
    {
        // Arrange (Given)
        SummaryViewModel summary = this._summary!;

        // Act (When)
        bool shown = summary.IsMonthByMonthShown;

        // Assert (Then)
        Assert.IsFalse(
            shown,
            "The month-by-month view should be hidden when every month is alike.");
        Assert.AreEqual(
            "January 2027 is the tightest month, with $3,250.00 left over.",
            summary.TightestMonth,
            "Take-home pay of $4,550 less $1,300 of expenses should leave $3,250 in the first month.");
    }

    /// <summary>
    /// Unit test to verify that an expense's row shows its share of every expense as a percentage to a tenth.
    /// </summary>
    [TestMethod]
    public void FixedRows_Rent_ShowsShareOfExpenses()
    {
        // Arrange (Given)
        SummaryViewModel summary = this._summary!;

        // Act (When)
        string share = summary.FixedRows[0].Share;

        // Assert (Then)
        Assert.AreEqual(
            "76.9%",
            share,
            "$1,000 of $1,300 in expenses should show as 76.9%.");
    }

    /// <summary>
    /// Unit test to verify that a set-amount deduction shows as taken away, with its share of gross pay.
    /// </summary>
    [TestMethod]
    public void IncomeRows_FixedDeduction_ShowsAmountTakenAndShareOfGrossPay()
    {
        // Arrange (Given)
        SummaryViewModel summary = this._summary!;

        // Act (When)
        SummaryRow row = summary.IncomeRows[3];

        // Assert (Then)
        Assert.AreEqual(
            "Health insurance",
            row.Label,
            "The set-amount deduction should follow the paycheck, gross pay and the percentage deduction.");
        Assert.AreEqual(
            "-$130.00",
            row.Monthly,
            "Twenty-six premiums of $60 should show as $130 taken each month.");
        Assert.AreEqual(
            "2.5%",
            row.Share,
            "$130 of $5,200 should show as 2.5% of gross pay.");
    }

    /// <summary>
    /// Unit test to verify that the bottom line's rows show no share, since they are measured against no one thing.
    /// </summary>
    [TestMethod]
    public void ResultRows_AnyBudget_ShowNoShare()
    {
        // Arrange (Given)
        SummaryViewModel summary = this._summary!;

        // Act (When)
        string share = summary.ResultRows[2].Share;

        // Assert (Then)
        Assert.AreEqual(
            string.Empty,
            share,
            "What is left over should show no share.");
    }

    #endregion Public Methods

    #region Private Methods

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
