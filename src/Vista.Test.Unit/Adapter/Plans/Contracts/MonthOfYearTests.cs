namespace Vista.Test.Unit.Adapter.Plans.Contracts;

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="MonthOfYear"/> struct.
/// </summary>
[TestClass]
public sealed class MonthOfYearTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that December is accepted as the twelfth month.
    /// </summary>
    [TestMethod]
    public void Constructor_December_KeepsMonth()
    {
        // Arrange (Given)
        int december = 12;

        // Act (When)
        MonthOfYear month = new MonthOfYear(december);

        // Assert (Then)
        Assert.AreEqual(
            12,
            month.Month,
            "December should be kept as month 12.");
    }

    /// <summary>
    /// Unit test to verify that a month before January is refused.
    /// </summary>
    [TestMethod]
    public void Constructor_MonthZero_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new MonthOfYear(0);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A month before January should throw ArgumentOutOfRangeException.");
    }

    #endregion Public Methods
}
