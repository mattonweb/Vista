namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying how the <see cref="IncomeStepViewModel"/> class lets a deduction be taken from
/// one earner's pay. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class IncomeStepViewModelTests
{
    private IncomeStepViewModel? _income;

    /// <summary>
    /// Creates the instance under test before each test, loaded with paychecks for Alex and Sam and a 401(k) taken
    /// from Alex's pay alone.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._income = new IncomeStepViewModel();
        this._income.Load(new Income
        {
            Paychecks =
            [
                new Paycheck
                {
                    Earner = new PersonName("Alex"),
                    GrossPay = new Money(2400m),
                    Frequency = PaymentFrequency.EveryTwoWeeks,
                },
                new Paycheck
                {
                    Earner = new PersonName("Sam"),
                    GrossPay = new Money(3000m),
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
        });
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a deduction can be taken from all pay or from each earner's.
    /// </summary>
    [TestMethod]
    public void PayFrom_TwoEarners_ListsAllPayAndEachEarner()
    {
        // Arrange (Given)
        IncomeStepViewModel income = this._income!;

        // Act (When)
        string[] labels = [.. income.PayFrom.Select(choice => choice.Label)];

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { "All pay", "Alex", "Sam" },
            labels,
            "The list should offer all pay, then each earner once.");
    }

    /// <summary>
    /// Unit test to verify that a loaded deduction keeps the earner it is taken from.
    /// </summary>
    [TestMethod]
    public void ToIncome_DeductionFromAlex_KeepsEarner()
    {
        // Arrange (Given)
        IncomeStepViewModel income = this._income!;

        // Act (When)
        Income? result = income.ToIncome();

        // Assert (Then)
        Assert.IsNotNull(
            result,
            "The income should be complete.");
        Assert.AreEqual(
            new PersonName("Alex"),
            result.Deductions[0].Earner,
            "The 401(k) should still be taken from Alex's pay.");
    }

    /// <summary>
    /// Unit test to verify that when no paycheck names the earner a deduction is taken from any longer, the step asks
    /// whose pay it is taken from.
    /// </summary>
    [TestMethod]
    public void Problem_EarnerRenamed_AsksWhosePay()
    {
        // Arrange (Given)
        IncomeStepViewModel income = this._income!;

        // Act (When)
        income.Paychecks.Items[0].Earner = "Alexis";

        // Assert (Then)
        Assert.AreEqual(
            "Choose whose pay 401(k) is taken from.",
            income.Problem,
            "A deduction from an earner no paycheck names should be a problem.");
        Assert.IsNull(
            income.ToIncome(),
            "The income should not be complete.");
    }

    #endregion Public Methods
}
