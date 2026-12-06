namespace Vista.Test.Unit.Adapter.Plans.Contracts;

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="LineName"/> struct.
/// </summary>
[TestClass]
public sealed class LineNameTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that an ordinary name is kept as given.
    /// </summary>
    [TestMethod]
    public void Constructor_OrdinaryName_KeepsValue()
    {
        // Arrange (Given)
        string name = "Groceries";

        // Act (When)
        LineName lineName = new LineName(name);

        // Assert (Then)
        Assert.AreEqual(
            "Groceries",
            lineName.Value,
            "The name should be kept as given.");
    }

    /// <summary>
    /// Unit test to verify that a blank name is refused.
    /// </summary>
    [TestMethod]
    public void Constructor_Blank_ThrowsArgumentException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new LineName("   ");
        }
        catch (ArgumentException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A blank name should throw ArgumentException.");
    }

    /// <summary>
    /// Unit test to verify that a name with space at an end is refused, so two lines cannot differ only by a space.
    /// </summary>
    [TestMethod]
    public void Constructor_TrailingSpace_ThrowsArgumentException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new LineName("Groceries ");
        }
        catch (ArgumentException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A name ending in a space should throw ArgumentException.");
    }

    #endregion Public Methods
}
