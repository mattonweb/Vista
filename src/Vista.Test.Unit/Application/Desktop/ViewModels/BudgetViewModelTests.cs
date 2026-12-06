namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying how the <see cref="BudgetViewModel"/> class moves between the budget page's
/// report and its details. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetViewModelTests
{
    private BudgetViewModel? _budget;

    /// <summary>
    /// Creates the instance under test before each test: a plan for Alex with $1,000 rent and $4,000 of monthly pay.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        Plan plan = new Plan
        {
            Household = new Household
            {
                People =
                [
                    new Person
                    {
                        Name = new PersonName("Alex"),
                        BirthDate = new DateOnly(2000, 1, 1),
                        Role = HouseholdRole.Self,
                    },
                ],
            },
            Budget = new Budget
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
                    Deductions = [],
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
                    },
                },
                FixedExpenses = [],
                VariableExpenses = [],
            },
        };
        BudgetSummary summary = new BudgetCalculator().Summarize(plan.Budget);
        this._budget = new BudgetViewModel(plan, new PlanPath(@"C:\Plans\Sample.vista"), summary);
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the budget page opens on the report.
    /// </summary>
    [TestMethod]
    public void IsReportShown_NewPage_IsTrue()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;

        // Act (When)
        bool shown = budget.IsReportShown;

        // Assert (Then)
        Assert.IsTrue(
            shown,
            "The budget page should open on the report.");
    }

    /// <summary>
    /// Unit test to verify that a group's card opens the details at that group.
    /// </summary>
    [TestMethod]
    public void ShowDetails_FixedExpenses_OpensDetailsAtFixedExpenses()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;

        // Act (When)
        budget.ShowDetailsCommand.Execute(BudgetGroup.Fixed);

        // Assert (Then)
        Assert.IsTrue(
            budget.IsDetailsShown,
            "The details should be shown.");
        Assert.IsFalse(
            budget.IsReportShown,
            "The report should give way to the details.");
        Assert.AreEqual(
            BudgetGroup.Fixed,
            budget.DetailsGroup,
            "The details should open at the fixed expenses.");
    }

    /// <summary>
    /// Unit test to verify that going back from the details shows the report again.
    /// </summary>
    [TestMethod]
    public void ShowReport_FromDetails_ShowsReport()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;
        budget.ShowDetailsCommand.Execute(BudgetGroup.Variable);

        // Act (When)
        budget.ShowReportCommand.Execute(null);

        // Assert (Then)
        Assert.IsTrue(
            budget.IsReportShown,
            "The report should be shown again.");
    }

    #endregion Public Methods
}
