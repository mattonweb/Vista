namespace Vista.Test.Unit.Adapter.Plans.Contracts;

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="Percentage"/> struct.
/// </summary>
[TestClass]
public sealed class PercentageTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a share over 100 percent is allowed, since rent can be more than a month's pay.
    /// </summary>
    [TestMethod]
    public void Constructor_OverOneHundred_KeepsValue()
    {
        // Arrange (Given)
        decimal percent = 120m;

        // Act (When)
        Percentage percentage = new Percentage(percent);

        // Assert (Then)
        Assert.AreEqual(
            120m,
            percentage.Percent,
            "A percentage over 100 should be kept as given.");
    }

    /// <summary>
    /// Unit test to verify that a negative percentage is refused.
    /// </summary>
    [TestMethod]
    public void Constructor_Negative_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new Percentage(-1m);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A negative percentage should throw ArgumentOutOfRangeException.");
    }

    #endregion Public Methods
}
