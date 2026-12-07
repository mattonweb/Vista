namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BudgetEdits"/> class, which changes a budget one
/// line at a time. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetEditsTests
{
    /// <summary>
    /// Alex's paycheck, the first of the sample budget's income.
    /// </summary>
    private static readonly LineRef AlexsPaycheck = new LineRef { Kind = LineKind.Paycheck, Index = 0 };

    #region Public Methods

    /// <summary>
    /// Unit test to verify that renaming an earner's only paycheck carries the new name to the deductions taken from
    /// that earner's pay.
    /// </summary>
    [TestMethod]
    public void Apply_EarnerRenamed_DeductionsFollow()
    {
        // Arrange (Given)
        Budget budget = Sample();
        PaycheckRowViewModel row = (PaycheckRowViewModel)BudgetEdits.RowFor(budget, AlexsPaycheck);
        row.Earner = "Alexis";

        // Act (When)
        Budget? changed = BudgetEdits.Apply(budget, LineKind.Paycheck, AlexsPaycheck, row);

        // Assert (Then)
        Assert.IsNotNull(
            changed,
            "The paycheck should be complete.");
        Assert.AreEqual(
            new PersonName("Alexis"),
            changed.Income.Paychecks[0].Earner,
            "The paycheck should carry the new name.");
        Assert.AreEqual(
            new PersonName("Alexis"),
            changed.Income.Deductions[0].Earner,
            "The 401(k) should still be taken from the same person's pay.");
    }

    /// <summary>
    /// Unit test to verify that an earner's last paycheck cannot be removed while a deduction is taken from it.
    /// </summary>
    [TestMethod]
    public void RemoveProblem_LastPaycheckWithDeduction_SaysWhy()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        string problem = BudgetEdits.RemoveProblem(budget, AlexsPaycheck);

        // Assert (Then)
        Assert.AreEqual(
            "401(k) is taken from Alex's pay. Change it to All pay or remove it first.",
            problem,
            "Removing the paycheck should be refused, with the reason.");
    }

    /// <summary>
    /// Unit test to verify that removing a fixed expense leaves the others in order.
    /// </summary>
    [TestMethod]
    public void Remove_FirstFixedExpense_LeavesTheRest()
    {
        // Arrange (Given)
        Budget budget = Sample();

        // Act (When)
        Budget changed = BudgetEdits.Remove(budget, new LineRef { Kind = LineKind.FixedExpense, Index = 0 });

        // Assert (Then)
        Assert.HasCount(
            1,
            changed.FixedExpenses,
            "One fixed expense should be left.");
        Assert.AreEqual(
            new LineName("Phone"),
            changed.FixedExpenses[0].Name,
            "The phone should be the fixed expense left.");
    }

    /// <summary>
    /// Unit test to verify that a row that is not complete changes nothing.
    /// </summary>
    [TestMethod]
    public void Apply_ExpenseWithoutAmount_ReturnsNull()
    {
        // Arrange (Given)
        Budget budget = Sample();
        ExpenseRowViewModel row = new ExpenseRowViewModel(Necessity.Want) { Name = "Gym" };

        // Act (When)
        Budget? changed = BudgetEdits.Apply(budget, LineKind.FixedExpense, null, row);

        // Assert (Then)
        Assert.IsNull(
            changed,
            "An expense without an amount should not be added.");
    }

    /// <summary>
    /// Unit test to verify that a new variable expense starts as a want and a new fixed one as a need.
    /// </summary>
    [TestMethod]
    public void NewRow_Expenses_StartAsUsualForTheirGroup()
    {
        // Arrange (Given)
        LineKind fixedKind = LineKind.FixedExpense;
        LineKind variableKind = LineKind.VariableExpense;

        // Act (When)
        ExpenseRowViewModel fixedRow = (ExpenseRowViewModel)BudgetEdits.NewRow(fixedKind);
        ExpenseRowViewModel variableRow = (ExpenseRowViewModel)BudgetEdits.NewRow(variableKind);

        // Assert (Then)
        Assert.AreEqual(
            Necessity.Need,
            fixedRow.Necessity.Value,
            "A new fixed expense should start as a need.");
        Assert.AreEqual(
            Necessity.Want,
            variableRow.Necessity.Value,
            "A new variable expense should start as a want.");
    }

    /// <summary>
    /// Unit test to verify that the rent's row does not ask whether it is a need or a want, and saves as a need.
    /// </summary>
    [TestMethod]
    public void RowFor_Rent_IsHousingAndSavesAsNeed()
    {
        // Arrange (Given)
        Budget budget = Sample();
        LineRef rent = new LineRef { Kind = LineKind.Housing, Index = 0 };

        ExpenseRowViewModel row = (ExpenseRowViewModel)BudgetEdits.RowFor(budget, rent);
        row.Necessity = Choices.For(Necessity.Want);

        // Act (When)
        BudgetLine? saved = row.ToLine();

        // Assert (Then)
        Assert.IsTrue(
            row.IsHousing,
            "The rent's row should be marked as housing, so the editor does not ask.");
        Assert.IsNotNull(
            saved,
            "The rent's row should be complete.");
        Assert.AreEqual(
            Necessity.Need,
            saved.Necessity,
            "The rent should always be saved as a need.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented budget: Alex's $4,000 a month, a 6 percent 401(k) from Alex's pay, $1,000 rent, and internet
    /// and phone as fixed expenses.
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
                        GrossPay = new Money(4000m),
                        Frequency = PaymentFrequency.Monthly,
                    },
                ],
                Deductions =
                [
                    new Deduction
                    {
                        Name = new LineName("401(k)"),
                        Kind = DeductionKind.Savings,
                        Rate = new Percentage(6m),
                        Earner = new PersonName("Alex"),
                    },
                ],
                FixedDeductions = [],
            },
            Housing = new Housing { Kind = HousingKind.Rent, Payment = Line("Rent", 1000m) },
            FixedExpenses = [Line("Internet", 75m), Line("Phone", 70m)],
            VariableExpenses = [],
        };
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
