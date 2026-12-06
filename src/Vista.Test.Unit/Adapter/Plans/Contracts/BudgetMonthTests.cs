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

    #endregion Public Methods
}
