namespace Vista.Adapter.Plans.Contracts;

using System;

/// <summary>
/// A member of the household. The birth date lets Vista give each person's age on any date in the plan.
/// </summary>
public sealed record Person
{
    /// <summary>
    /// Gets the name the person goes by in the plan.
    /// </summary>
    required public PersonName Name { get; init; }

    /// <summary>
    /// Gets the person's date of birth.
    /// </summary>
    required public DateOnly BirthDate { get; init; }

    /// <summary>
    /// Gets the person's place in the household.
    /// </summary>
    required public HouseholdRole Role { get; init; }
}
