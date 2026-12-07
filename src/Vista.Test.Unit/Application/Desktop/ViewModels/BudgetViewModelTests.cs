namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System;
using System.IO.Abstractions.TestingHelpers;
using System.Threading.Tasks;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;
using Vista.Application.Desktop.DTOs;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Contains unit tests for verifying how the <see cref="BudgetViewModel"/> class moves between the budget page's
/// report and its details, and edits the budget a line at a time, with the plans adapter's own services on an
/// in-memory file system. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class BudgetViewModelTests
{
    /// <summary>
    /// The plan's file on the in-memory file system.
    /// </summary>
    private static readonly PlanPath Location = new PlanPath(@"C:\Plans\Sample.vista");

    private MockFileSystem? _fileSystem;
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
                        Necessity = Necessity.Need,
                    },
                },
                FixedExpenses = [],
                VariableExpenses = [],
            },
        };
        this._fileSystem = new MockFileSystem();
        this._fileSystem.AddDirectory(@"C:\Plans");
        PlanServices services = new PlanServices
        {
            Calculator = new BudgetCalculator(),
            Starters = new StarterBudgets(),
            Files = new PlanFiles(this._fileSystem),
            Clock = new FakeTimeProvider(new DateTimeOffset(2027, 3, 15, 12, 0, 0, TimeSpan.Zero)),
        };
        BudgetSummary summary = services.Calculator.Summarize(plan.Budget);
        this._budget = new BudgetViewModel(plan, Location, summary, services);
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

    /// <summary>
    /// Unit test to verify that saving an edited line writes the plan's file at once and shows the change.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [TestMethod]
    public async Task SaveEdit_RentRaised_SavesFileAndShowsChange()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;
        budget.EditLineCommand.Execute(new LineRef { Kind = LineKind.Housing, Index = 0 });
        ((ExpenseRowViewModel)budget.Editor!.Row).Amount = 1200m;

        // Act (When)
        await budget.SaveEditCommand.ExecuteAsync(null);
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);

        // Assert (Then)
        Assert.IsNull(
            budget.Editor,
            "The editor should close once the change is saved.");
        StringAssert.Contains(
            text,
            "\"amount\": 1200",
            "The plan's file should hold the new rent.");
        Assert.AreEqual(
            "$1,200.00",
            budget.Report.Expenses,
            "The report should show the new rent as the month's expenses.");
    }

    /// <summary>
    /// Unit test to verify that a new expense is added at the end of its list.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [TestMethod]
    public async Task SaveEdit_NewVariableExpense_AddsIt()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;
        budget.AddLineCommand.Execute(LineKind.VariableExpense);
        ExpenseRowViewModel row = (ExpenseRowViewModel)budget.Editor!.Row;
        row.Name = "Groceries";
        row.Amount = 300m;

        // Act (When)
        await budget.SaveEditCommand.ExecuteAsync(null);

        // Assert (Then)
        Assert.HasCount(
            1,
            budget.Plan.Budget.VariableExpenses,
            "The budget should hold the new expense.");
        Assert.AreEqual(
            "Groceries",
            budget.Summary.VariableRows[0].Label,
            "The details should show the new expense.");
    }

    /// <summary>
    /// Unit test to verify that an editor whose fields are not complete cannot save.
    /// </summary>
    [TestMethod]
    public void SaveEdit_NewExpenseWithoutName_CannotSave()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;

        // Act (When)
        budget.AddLineCommand.Execute(LineKind.FixedExpense);

        // Assert (Then)
        Assert.IsFalse(
            budget.SaveEditCommand.CanExecute(null),
            "A new expense without a name should not be saved.");
        Assert.AreEqual(
            "Enter a name for each expense.",
            budget.Editor!.Message,
            "The editor should say what is missing.");
    }

    /// <summary>
    /// Unit test to verify that the rent cannot be removed, since a budget always has one.
    /// </summary>
    [TestMethod]
    public void EditLine_Rent_CannotRemove()
    {
        // Arrange (Given)
        BudgetViewModel budget = this._budget!;

        // Act (When)
        budget.EditLineCommand.Execute(new LineRef { Kind = LineKind.Housing, Index = 0 });

        // Assert (Then)
        Assert.IsFalse(
            budget.RemoveEditCommand.CanExecute(null),
            "The rent should not be removable.");
    }

    #endregion Public Methods
}
