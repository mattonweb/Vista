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
/// Contains unit tests for verifying the behavior of the <see cref="WizardViewModel"/> class, with the plans
/// adapter's own services on an in-memory file system and a fixed clock. Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class WizardViewModelTests
{
    /// <summary>
    /// Where the fake Save dialog says to save the plan.
    /// </summary>
    private static readonly PlanPath Location = new PlanPath(@"C:\Plans\Sample.vista");

    private MockFileSystem? _fileSystem;
    private WizardViewModel? _wizard;

    /// <summary>
    /// Creates the instance under test before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._fileSystem = new MockFileSystem();
        this._fileSystem.AddDirectory(@"C:\Plans");
        PlanServices services = new PlanServices
        {
            Calculator = new BudgetCalculator(),
            Starters = new StarterBudgets(),
            Files = new PlanFiles(this._fileSystem),
            Clock = new FakeTimeProvider(new DateTimeOffset(2027, 3, 15, 12, 0, 0, TimeSpan.Zero)),
        };
        this._wizard = new WizardViewModel(services, new FakeWindowServices(Location), null);
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a new wizard cannot go on until the person has entered their name and birth date.
    /// </summary>
    [TestMethod]
    public void NextCommand_HouseholdIncomplete_CannotExecute()
    {
        // Arrange (Given)
        WizardViewModel wizard = this._wizard!;

        // Act (When)
        bool canGoOn = wizard.NextCommand.CanExecute(null);

        // Assert (Then)
        Assert.IsFalse(
            canGoOn,
            "The wizard should not go on while the person's name and birth date are missing.");
        Assert.AreNotEqual(
            string.Empty,
            wizard.Problem,
            "The wizard should say what is missing.");
    }

    /// <summary>
    /// Unit test to verify that leaving the household step starts the budget from the starting figures, with a
    /// paycheck for the person.
    /// </summary>
    [TestMethod]
    public void NextCommand_HouseholdComplete_StartsBudgetFromStarterFigures()
    {
        // Arrange (Given)
        WizardViewModel wizard = this._wizard!;
        EnterPerson(wizard);

        // Act (When)
        wizard.NextCommand.Execute(null);

        // Assert (Then)
        Assert.AreEqual(
            WizardStep.Income,
            wizard.Step,
            "The wizard should go on to the income step.");
        Assert.HasCount(
            1,
            wizard.Income.Paychecks.Items,
            "The person should start with one paycheck.");
        Assert.IsNotNull(
            wizard.Summary,
            "The wizard should show the budget's bottom line once there is a budget.");
    }

    /// <summary>
    /// Unit test to verify that choosing Own stops the wizard at the housing step in this phase.
    /// </summary>
    [TestMethod]
    public void NextCommand_OwnChosen_CannotExecute()
    {
        // Arrange (Given)
        WizardViewModel wizard = this._wizard!;
        EnterPerson(wizard);
        wizard.NextCommand.Execute(null);
        wizard.NextCommand.Execute(null);

        // Act (When)
        wizard.Housing.IsOwning = true;

        // Assert (Then)
        Assert.AreEqual(
            WizardStep.Housing,
            wizard.Step,
            "The wizard should be on the housing step.");
        Assert.IsFalse(
            wizard.NextCommand.CanExecute(null),
            "The wizard should not go on while Own is chosen.");
    }

    /// <summary>
    /// Unit test to verify that Finish saves the plan where the person chose and says the wizard is done.
    /// </summary>
    [TestMethod]
    public async Task FinishCommand_CompletePlan_SavesAndRaisesSaved()
    {
        // Arrange (Given)
        WizardViewModel wizard = this._wizard!;
        BudgetViewModel? saved = null;
        wizard.Saved += (_, e) => saved = e;
        EnterPerson(wizard);
        for (int step = 0; step < 5; step++)
        {
            wizard.NextCommand.Execute(null);
        }

        // Act (When)
        await wizard.FinishCommand.ExecuteAsync(null);

        // Assert (Then)
        Assert.IsNotNull(
            saved,
            "Finish should say the wizard is done.");
        Assert.IsTrue(
            this._fileSystem!.File.Exists(Location.Value),
            "Finish should save the plan file where the person chose.");
        Assert.AreEqual(
            new BudgetMonth(2027, 3),
            saved.Plan.Budget.Starts,
            "A new plan's budget should start in the month it was made.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Enters the person's name and birth date in the household step's first row.
    /// </summary>
    /// <param name="wizard">The wizard.</param>
    private static void EnterPerson(WizardViewModel wizard)
    {
        PersonRowViewModel row = wizard.Household.People.Items[0];
        row.Name = "Alex";
        row.BirthDate = new DateTime(2005, 6, 1, 0, 0, 0, DateTimeKind.Unspecified);
    }

    #endregion Private Methods
}
