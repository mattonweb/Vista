namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="LineEditorViewModel"/> class. Every name and figure
/// is invented.
/// </summary>
[TestClass]
public sealed class LineEditorViewModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the editor offers an expense's own first month when it is outside the five years it
    /// lists, so the drop-down list can show it.
    /// </summary>
    [TestMethod]
    public void Constructor_FirstMonthBeforeBudget_IsOffered()
    {
        // Arrange (Given)
        ExpenseRowViewModel row = new ExpenseRowViewModel(Necessity.Need)
        {
            Name = "Car payment",
            Amount = 300m,
            FirstMonth = Choices.FirstMonth(new BudgetMonth(2025, 6)),
        };

        // Act (When)
        LineEditorViewModel editor = new LineEditorViewModel(
            LineKind.FixedExpense,
            null,
            row,
            [],
            new BudgetMonth(2027, 1));

        // Assert (Then)
        Assert.HasCount(
            62,
            editor.FirstMonths,
            "The list should hold already paying, June 2025 and the sixty months from January 2027.");
        Assert.AreEqual(
            row.FirstMonth,
            editor.FirstMonths[1],
            "June 2025 should come first after already paying.");
        Assert.AreEqual(
            Choices.LastMonth(null),
            editor.LastMonths[0],
            "The last months should start with no end.");
    }

    #endregion Public Methods
}
