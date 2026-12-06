namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A household member's place in the household.
/// </summary>
public enum HouseholdRole
{
    /// <summary>
    /// The person the plan belongs to.
    /// </summary>
    Self,

    /// <summary>
    /// Their spouse or partner.
    /// </summary>
    Spouse,

    /// <summary>
    /// A child, of any age: an adult child's age is context when reviewing a plan.
    /// </summary>
    Child,
}
