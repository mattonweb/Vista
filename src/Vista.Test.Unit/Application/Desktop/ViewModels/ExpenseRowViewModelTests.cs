namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ExpenseRowViewModel"/> class. Every name and figure
/// is invented.
/// </summary>
[TestClass]
public sealed class ExpenseRowViewModelTests
{
    private ExpenseRowViewModel? _row;

    /// <summary>
    /// Creates the instance under test before each test: car insurance of $600 twice a year, due in March.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._row = new ExpenseRowViewModel(Necessity.Need)
        {
            Name = "Car insurance",
            Amount = 600m,
            Frequency = Choices.For(PaymentFrequency.TwiceAYear),
            DueMonth = Choices.For(new MonthOfYear(3)),
        };
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a twice-a-year expense keeps the month it is due.
    /// </summary>
    [TestMethod]
    public void ToLine_TwiceAYear_KeepsDueMonth()
    {
        // Arrange (Given)
        ExpenseRowViewModel row = this._row!;

        // Act (When)
        BudgetLine? line = row.ToLine();

        // Assert (Then)
        Assert.IsTrue(
            row.TakesDueMonth,
            "A twice-a-year expense should take a due month.");
        Assert.AreEqual(
            new MonthOfYear(3),
            line?.DueMonth,
            "The expense should keep its due month.");
    }

    /// <summary>
    /// Unit test to verify that an expense changed to monthly drops its due month, which no longer applies.
    /// </summary>
    [TestMethod]
    public void ToLine_ChangedToMonthly_DropsDueMonth()
    {
        // Arrange (Given)
        ExpenseRowViewModel row = this._row!;
        row.Frequency = Choices.For(PaymentFrequency.Monthly);

        // Act (When)
        BudgetLine? line = row.ToLine();

        // Assert (Then)
        Assert.IsFalse(
            row.TakesDueMonth,
            "A monthly expense should not take a due month.");
        Assert.IsNotNull(
            line,
            "The expense should still be complete.");
        Assert.IsNull(
            line.DueMonth,
            "A monthly expense should have no due month.");
    }

    /// <summary>
    /// Unit test to verify that an expense keeps the months it starts and ends.
    /// </summary>
    [TestMethod]
    public void ToLine_FirstAndLastMonth_KeepsBoth()
    {
        // Arrange (Given)
        ExpenseRowViewModel row = this._row!;
        row.FirstMonth = Choices.FirstMonth(new BudgetMonth(2027, 3));
        row.LastMonth = Choices.LastMonth(new BudgetMonth(2029, 2));

        // Act (When)
        BudgetLine? line = row.ToLine();

        // Assert (Then)
        Assert.AreEqual(
            new BudgetMonth(2027, 3),
            line?.FirstMonth,
            "The expense should keep its first month.");
        Assert.AreEqual(
            new BudgetMonth(2029, 2),
            line?.LastMonth,
            "The expense should keep its last month.");
    }

    /// <summary>
    /// Unit test to verify that an expense whose last month comes before its first is not complete.
    /// </summary>
    [TestMethod]
    public void ToLine_LastMonthBeforeFirst_ReturnsNullAndSaysWhy()
    {
        // Arrange (Given)
        ExpenseRowViewModel row = this._row!;
        row.FirstMonth = Choices.FirstMonth(new BudgetMonth(2027, 3));
        row.LastMonth = Choices.LastMonth(new BudgetMonth(2027, 2));

        // Act (When)
        BudgetLine? line = row.ToLine();

        // Assert (Then)
        Assert.IsNull(
            line,
            "An expense that ends before it starts should not be complete.");
        Assert.AreEqual(
            "The last month of Car insurance comes before its first.",
            row.Problem,
            "The row should say why.");
    }

    #endregion Public Methods
}
