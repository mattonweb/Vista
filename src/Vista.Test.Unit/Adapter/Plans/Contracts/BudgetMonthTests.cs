namespace Vista.Test.Unit.Adapter.Plans.Contracts;

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BudgetMonth"/> struct.
/// </summary>
[TestClass]
public sealed class BudgetMonthTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that two months with the same year and month are equal.
    /// </summary>
    [TestMethod]
    public void Equals_SameYearAndMonth_ReturnsTrue()
    {
        // Arrange (Given)
        BudgetMonth first = new BudgetMonth(2027, 12);
        BudgetMonth second = new BudgetMonth(2027, 12);

        // Act (When)
        bool equal = first.Equals(second);

        // Assert (Then)
        Assert.IsTrue(
            equal,
            "Months with the same year and month should be equal.");
    }

    /// <summary>
    /// Unit test to verify that a thirteenth month is refused.
    /// </summary>
    [TestMethod]
    public void Constructor_MonthThirteen_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new BudgetMonth(2027, 13);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A month past December should throw ArgumentOutOfRangeException.");
    }

    /// <summary>
    /// Unit test to verify that adding months past December carries into the next year.
    /// </summary>
    [TestMethod]
    public void AddMonths_PastDecember_CarriesIntoNextYear()
    {
        // Arrange (Given)
        BudgetMonth november = new BudgetMonth(2026, 11);

        // Act (When)
        BudgetMonth later = november.AddMonths(3);

        // Assert (Then)
        Assert.AreEqual(
            new BudgetMonth(2027, 2),
            later,
            "Three months after November 2026 should be February 2027.");
    }

    /// <summary>
    /// Unit test to verify that adding no months gives the same month.
    /// </summary>
    [TestMethod]
    public void AddMonths_Zero_ReturnsSameMonth()
    {
        // Arrange (Given)
        BudgetMonth december = new BudgetMonth(2026, 12);

        // Act (When)
        BudgetMonth later = december.AddMonths(0);

        // Assert (Then)
        Assert.AreEqual(
            december,
            later,
            "Adding no months should give the same month.");
    }

    /// <summary>
    /// Unit test to verify that months compare by year before month.
    /// </summary>
    [TestMethod]
    public void CompareTo_DecemberAndNextJanuary_DecemberIsEarlier()
    {
        // Arrange (Given)
        BudgetMonth december = new BudgetMonth(2026, 12);
        BudgetMonth january = new BudgetMonth(2027, 1);

        // Act (When)
        int comparison = december.CompareTo(january);

        // Assert (Then)
        Assert.IsLessThan(
            0,
            comparison,
            "December 2026 should come before January 2027.");
        Assert.IsTrue(
            december < january && january > december,
            "The operators should agree with the comparison.");
    }

    /// <summary>
    /// Unit test to verify that a month is neither before nor after itself.
    /// </summary>
    [TestMethod]
    public void CompareTo_SameMonth_ReturnsZero()
    {
        // Arrange (Given)
        BudgetMonth march = new BudgetMonth(2027, 3);
        BudgetMonth same = new BudgetMonth(2027, 3);

        // Act (When)
        int comparison = march.CompareTo(same);

        // Assert (Then)
        Assert.AreEqual(
            0,
            comparison,
            "A month should compare equal to itself.");
        Assert.IsTrue(
            march <= same && march >= same,
            "A month should be both no later and no earlier than itself.");
    }

    #endregion Public Methods
}
