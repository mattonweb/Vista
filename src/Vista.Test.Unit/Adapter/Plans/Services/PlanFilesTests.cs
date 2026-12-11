namespace Vista.Test.Unit.Adapter.Plans.Services;

using System;
using System.IO.Abstractions.TestingHelpers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PlanFiles"/> class, on an in-memory file system.
/// Every name and figure is invented.
/// </summary>
[TestClass]
public sealed class PlanFilesTests
{
    /// <summary>
    /// The plan file's path on the in-memory file system.
    /// </summary>
    private static readonly PlanPath Location = new PlanPath(@"C:\Plans\Sample.vista");

    private MockFileSystem? _fileSystem;
    private PlanFiles? _files;

    /// <summary>
    /// Creates the instance under test before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._fileSystem = new MockFileSystem();
        this._fileSystem.AddDirectory(@"C:\Plans");
        this._files = new PlanFiles(this._fileSystem);
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a saved plan opens again unchanged.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_SavedPlan_ReturnsSamePlan()
    {
        // Arrange (Given)
        Plan plan = Sample();
        await this._files!.SaveAsync(Location, plan);

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.Opened,
            opening.Status,
            "A plan Vista saved should open.");
        Assert.IsNotNull(
            opening.Plan,
            "An opened plan should be returned.");
        Assert.AreEqual(
            plan.Household.People[0],
            opening.Plan.Household.People[0],
            "The household member should read back as saved.");
        Assert.AreEqual(
            plan.Budget.Housing,
            opening.Plan.Budget.Housing,
            "The housing should read back as saved.");
        Assert.AreEqual(
            plan.Budget.Starts,
            opening.Plan.Budget.Starts,
            "The budget's starting month should read back as saved.");
        Assert.AreEqual(
            plan.Budget.Income.Deductions[0],
            opening.Plan.Budget.Income.Deductions[0],
            "The deduction should read back as saved.");
        Assert.AreEqual(
            plan.Budget.Income.Deductions[1],
            opening.Plan.Budget.Income.Deductions[1],
            "A deduction from one earner's pay should read back as saved.");
        Assert.AreEqual(
            plan.Budget.Income.FixedDeductions[0],
            opening.Plan.Budget.Income.FixedDeductions[0],
            "The set-amount deduction should read back as saved.");
        Assert.AreEqual(
            plan.Budget.FixedExpenses[0],
            opening.Plan.Budget.FixedExpenses[0],
            "A bill's due month should read back as saved.");
        Assert.AreEqual(
            plan.Budget.FixedExpenses[1],
            opening.Plan.Budget.FixedExpenses[1],
            "A fixed expense marked as a want, with a first and a last month, should read back as saved.");
        Assert.AreEqual(
            plan.Budget.VariableExpenses[0],
            opening.Plan.Budget.VariableExpenses[0],
            "A variable expense marked as a need should read back as saved.");
    }

    /// <summary>
    /// Unit test to verify that the file is written with choices as words, so a person can read it.
    /// </summary>
    [TestMethod]
    public async Task SaveAsync_AnyPlan_WritesChoicesAsWords()
    {
        // Arrange (Given)
        Plan plan = Sample();

        // Act (When)
        PlanSaveStatus status = await this._files!.SaveAsync(Location, plan);
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);

        // Assert (Then)
        Assert.AreEqual(
            PlanSaveStatus.Saved,
            status,
            "The plan should be saved.");
        StringAssert.Contains(
            text,
            "\"everyTwoWeeks\"",
            "A frequency should be written as a word.");
        StringAssert.Contains(
            text,
            "\"starts\": \"2027-01\"",
            "The starting month should be written as year and month.");
        Assert.HasCount(
            3,
            Regex.Matches(text, "\"necessity\"", RegexOptions.None, TimeSpan.FromSeconds(1)),
            "Each expense but the rent should say whether it is a need or a want.");
    }

    /// <summary>
    /// Unit test to verify that a format 1 file written before expenses were marked as needs or wants still opens,
    /// with each fixed expense read as a need and each variable one as a want.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_FileWithoutNecessity_ReadsFixedAsNeedAndVariableAsWant()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        string older = Regex.Replace(
            text,
            ",\\s*\"necessity\": \"[a-z]+\"",
            string.Empty,
            RegexOptions.None,
            TimeSpan.FromSeconds(1));
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, older);

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.DoesNotContain(
            "necessity",
            older,
            "The test file should leave out needs and wants, as an older file does.");
        Assert.AreEqual(
            Necessity.Need,
            opening.Plan!.Budget.FixedExpenses[1].Necessity,
            "A fixed expense without one should be read as a need.");
        Assert.AreEqual(
            Necessity.Want,
            opening.Plan.Budget.VariableExpenses[0].Necessity,
            "A variable expense without one should be read as a want.");
    }

    /// <summary>
    /// Unit test to verify that a path with no file reads as missing.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_NoFile_ReturnsMissing()
    {
        // Arrange (Given)
        PlanPath path = new PlanPath(@"C:\Plans\None.vista");

        // Act (When)
        PlanOpening opening = await this._files!.OpenAsync(path);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.Missing,
            opening.Status,
            "A path with no file should read as missing.");
    }

    /// <summary>
    /// Unit test to verify that a file that is not JSON reads as not a plan.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_NotJson_ReturnsNotAPlan()
    {
        // Arrange (Given)
        this._fileSystem!.AddFile(Location.Value, new MockFileData("Groceries, 400"));

        // Act (When)
        PlanOpening opening = await this._files!.OpenAsync(Location);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.NotAPlan,
            opening.Status,
            "A file that is not JSON should read as not a plan.");
        Assert.IsNull(
            opening.Plan,
            "No plan should be returned for a file that is not a plan.");
    }

    /// <summary>
    /// Unit test to verify that a file from a newer version of Vista is not read as this version's.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_NewerFormat_ReturnsNewerFormat()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, text.Replace("\"format\": 1", "\"format\": 99", StringComparison.Ordinal));

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.NewerFormat,
            opening.Status,
            "A file with a later format should read as from a newer version.");
    }

    /// <summary>
    /// Unit test to verify that a format 1 file written before set-amount deductions existed still opens, with none.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_FileWithoutFixedDeductions_OpensWithNone()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        string older = Regex.Replace(
            text,
            "\"fixedDeductions\": \\[[^\\]]*\\],",
            string.Empty,
            RegexOptions.None,
            TimeSpan.FromSeconds(1));
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, older);

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.DoesNotContain(
            "fixedDeductions",
            older,
            "The test file should leave out the set-amount deductions, as an older file does.");
        Assert.AreEqual(
            PlanOpenStatus.Opened,
            opening.Status,
            "A format 1 file without set-amount deductions should still open.");
        Assert.IsEmpty(
            opening.Plan!.Budget.Income.FixedDeductions,
            "A file without set-amount deductions should open with none.");
    }

    /// <summary>
    /// Unit test to verify that a due month past December makes the file read as not a plan.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_DueMonthThirteen_ReturnsNotAPlan()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, text.Replace("\"dueMonth\": 3", "\"dueMonth\": 13", StringComparison.Ordinal));

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.NotAPlan,
            opening.Status,
            "A due month past December should make the file read as not a plan.");
    }

    /// <summary>
    /// Unit test to verify that a last month not written as a year and month makes the file read as not a plan.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_LastMonthNotYearAndMonth_ReturnsNotAPlan()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        string broken = text.Replace("\"lastMonth\": \"2028-02\"", "\"lastMonth\": \"February\"", StringComparison.Ordinal);
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, broken);

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.AreNotEqual(
            text,
            broken,
            "The saved file should hold the last month as 2028-02.");
        Assert.AreEqual(
            PlanOpenStatus.NotAPlan,
            opening.Status,
            "A last month that is not a year and month should make the file read as not a plan.");
    }

    /// <summary>
    /// Unit test to verify that a file whose values a plan cannot hold reads as not a plan.
    /// </summary>
    [TestMethod]
    public async Task OpenAsync_NegativeRate_ReturnsNotAPlan()
    {
        // Arrange (Given)
        await this._files!.SaveAsync(Location, Sample());
        string text = await this._fileSystem!.File.ReadAllTextAsync(Location.Value);
        await this._fileSystem.File.WriteAllTextAsync(Location.Value, text.Replace("\"rate\": 10", "\"rate\": -10", StringComparison.Ordinal));

        // Act (When)
        PlanOpening opening = await this._files.OpenAsync(Location);

        // Assert (Then)
        Assert.AreEqual(
            PlanOpenStatus.NotAPlan,
            opening.Status,
            "A negative deduction rate should make the file read as not a plan.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets an invented plan. Its fixed expenses hold a want and its variable expenses a need, the opposite of what a
    /// line without one is read as; the want runs from March 2027 to February 2028.
    /// </summary>
    /// <returns>The plan.</returns>
    private static Plan Sample()
    {
        BudgetLine rent = new BudgetLine
        {
            Name = new LineName("Rent"),
            Amount = new Money(1000m),
            Frequency = PaymentFrequency.Monthly,
            Necessity = Necessity.Need,
        };
        return new Plan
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
                        new Deduction
                        {
                            Name = new LineName("401(k)"),
                            Kind = DeductionKind.Savings,
                            Rate = new Percentage(6m),
                            Earner = new PersonName("Alex"),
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
                Housing = new Housing { Kind = HousingKind.Rent, Payment = rent },
                FixedExpenses =
                [
                    new BudgetLine
                    {
                        Name = new LineName("Car insurance"),
                        Amount = new Money(600m),
                        Frequency = PaymentFrequency.TwiceAYear,
                        Necessity = Necessity.Need,
                        DueMonth = new MonthOfYear(3),
                    },
                    new BudgetLine
                    {
                        Name = new LineName("Streaming"),
                        Amount = new Money(15m),
                        Frequency = PaymentFrequency.Monthly,
                        Necessity = Necessity.Want,
                        FirstMonth = new BudgetMonth(2027, 3),
                        LastMonth = new BudgetMonth(2028, 2),
                    },
                ],
                VariableExpenses =
                [
                    new BudgetLine
                    {
                        Name = new LineName("Groceries"),
                        Amount = new Money(300m),
                        Frequency = PaymentFrequency.Monthly,
                        Necessity = Necessity.Need,
                    },
                ],
            },
        };
    }

    #endregion Private Methods
}
