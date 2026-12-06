namespace Vista.Adapter.Plans.Entities;

using System;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A household member, as a plan file holds one.
/// </summary>
internal sealed record PersonEntry
{
    /// <summary>
    /// Gets the person's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the person's date of birth, written as <c>yyyy-MM-dd</c>.
    /// </summary>
    required public DateOnly BirthDate { get; init; }

    /// <summary>
    /// Gets the person's place in the household.
    /// </summary>
    required public HouseholdRole Role { get; init; }
}
