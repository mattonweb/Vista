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

    #endregion Public Methods

    #region Private Methods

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
