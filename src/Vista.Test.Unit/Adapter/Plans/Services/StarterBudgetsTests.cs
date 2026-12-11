namespace Vista.Test.Unit.Adapter.Plans.Services;

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="StarterBudgets"/> class. Every name is invented.
/// </summary>
[TestClass]
public sealed class StarterBudgetsTests
{
    private StarterBudgets? _starters;

    /// <summary>
    /// Creates the instance under test before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        this._starters = new StarterBudgets();
    }

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the person and their spouse each get a paycheck, and a child does not.
    /// </summary>
    [TestMethod]
    public void ForRenter_HouseholdWithChild_GivesPaychecksToAdultsOnly()
    {
        // Arrange (Given)
        Household household = new Household
        {
            People =
            [
                Person("Alex", HouseholdRole.Self),
                Person("Sam", HouseholdRole.Spouse),
                Person("Jo", HouseholdRole.Child),
            ],
        };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { new PersonName("Alex"), new PersonName("Sam") },
            budget.Income.Paychecks.Select(paycheck => paycheck.Earner).ToArray(),
            "Only the person and their spouse should start with a paycheck.");
    }

    /// <summary>
    /// Unit test to verify that the starting budget is a renter's, starting in the month asked for.
    /// </summary>
    [TestMethod]
    public void ForRenter_AnyHousehold_StartsAsRenterInGivenMonth()
    {
        // Arrange (Given)
        Household household = new Household { People = [Person("Alex", HouseholdRole.Self)] };
        BudgetMonth starts = new BudgetMonth(2027, 3);

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, starts);

        // Assert (Then)
        Assert.AreEqual(
            HousingKind.Rent,
            budget.Housing.Kind,
            "The starting budget should be a renter's.");
        Assert.AreEqual(
            starts,
            budget.Starts,
            "The starting budget should start in the month asked for.");
    }

    /// <summary>
    /// Unit test to verify that FICA starts at the employee's share set by law.
    /// </summary>
    [TestMethod]
    public void ForRenter_AnyHousehold_SetsFicaAtStatutoryRate()
    {
        // Arrange (Given)
        Household household = new Household { People = [Person("Alex", HouseholdRole.Self)] };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));
        Deduction? fica = budget.Income.Deductions.FirstOrDefault(deduction => deduction.Name.Value == "FICA");

        // Assert (Then)
        Assert.IsNotNull(
            fica,
            "The starting deductions should include FICA.");
        Assert.AreEqual(
            new Percentage(7.65m),
            fica.Rate,
            "FICA should be 6.2 percent Social Security and 1.45 percent Medicare.");
    }

    /// <summary>
    /// Unit test to verify that a household of one starts with the single-coverage health insurance premium.
    /// </summary>
    [TestMethod]
    public void ForRenter_HouseholdOfOne_StartsWithSingleCoverage()
    {
        // Arrange (Given)
        Household household = new Household { People = [Person("Alex", HouseholdRole.Self)] };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));

        // Assert (Then)
        Assert.AreEqual(
            new Money(64m),
            HealthInsurance(budget).Amount,
            "A household of one should start with single coverage.");
    }

    /// <summary>
    /// Unit test to verify that a household with a spouse starts with the family-coverage health insurance premium,
    /// taken as a benefit from each paycheck.
    /// </summary>
    [TestMethod]
    public void ForRenter_HouseholdWithSpouse_StartsWithFamilyCoverage()
    {
        // Arrange (Given)
        Household household = new Household
        {
            People = [Person("Alex", HouseholdRole.Self), Person("Sam", HouseholdRole.Spouse)],
        };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));
        FixedDeduction premium = HealthInsurance(budget);

        // Assert (Then)
        Assert.AreEqual(
            new Money(287m),
            premium.Amount,
            "A household with a spouse should start with family coverage.");
        Assert.AreEqual(
            DeductionKind.Benefit,
            premium.Kind,
            "A health insurance premium should be a benefit.");
        Assert.AreEqual(
            PaymentFrequency.EveryTwoWeeks,
            premium.Frequency,
            "The premium should come out of each starting paycheck, every two weeks.");
    }

    /// <summary>
    /// Unit test to verify that a null household is refused.
    /// </summary>
    [TestMethod]
    public void ForRenter_NullHousehold_ThrowsArgumentNullException()
    {
        // Arrange (Given)
        Household? household = null;
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            this._starters!.ForRenter(household!, new BudgetMonth(2027, 1));
        }
        catch (ArgumentNullException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "ForRenter should throw ArgumentNullException when the household is null.");
    }

    /// <summary>
    /// Unit test to verify that the starting expenses are marked as needs or wants, whatever group they are in.
    /// </summary>
    [TestMethod]
    public void ForRenter_AnyHousehold_MarksEachExpenseAsNeedOrWant()
    {
        // Arrange (Given)
        Household household = new Household { People = [Person("Alex", HouseholdRole.Self)] };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));
        BudgetLine groceries = budget.VariableExpenses.First(line => line.Name.Value == "Groceries");
        BudgetLine gym = budget.FixedExpenses.First(line => line.Name.Value == "Gym");

        // Assert (Then)
        Assert.AreEqual(
            Necessity.Need,
            groceries.Necessity,
            "Groceries should be a need, though they are a variable expense.");
        Assert.AreEqual(
            Necessity.Want,
            gym.Necessity,
            "A gym should be a want, though it is a fixed expense.");
    }

    /// <summary>
    /// Unit test to verify that the starting variable expenses include household supplies, as a need.
    /// </summary>
    [TestMethod]
    public void ForRenter_AnyHousehold_StartsWithHouseholdSuppliesAsNeed()
    {
        // Arrange (Given)
        Household household = new Household { People = [Person("Alex", HouseholdRole.Self)] };

        // Act (When)
        Budget budget = this._starters!.ForRenter(household, new BudgetMonth(2027, 1));
        BudgetLine? supplies = budget.VariableExpenses
            .FirstOrDefault(line => line.Name.Value == "Household supplies");

        // Assert (Then)
        Assert.IsNotNull(
            supplies,
            "The starting variable expenses should include household supplies.");
        Assert.AreEqual(
            new Money(50m),
            supplies.Amount,
            "Household supplies should start at $50.");
        Assert.AreEqual(
            Necessity.Need,
            supplies.Necessity,
            "Household supplies should be a need.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets a budget's health insurance premium, failing the test when there is none.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <returns>The premium.</returns>
    private static FixedDeduction HealthInsurance(Budget budget)
    {
        FixedDeduction? premium = budget.Income.FixedDeductions
            .FirstOrDefault(deduction => deduction.Name.Value == "Health insurance");
        Assert.IsNotNull(
            premium,
            "The starting budget should include a health insurance premium.");
        return premium;
    }

    /// <summary>
    /// Gets an invented household member.
    /// </summary>
    /// <param name="name">Their name.</param>
    /// <param name="role">Their place in the household.</param>
    /// <returns>The member.</returns>
    private static Person Person(string name, HouseholdRole role)
    {
        return new Person { Name = new PersonName(name), BirthDate = new DateOnly(2000, 1, 1), Role = role };
    }

    #endregion Private Methods
}
