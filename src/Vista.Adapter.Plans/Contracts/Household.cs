namespace Vista.Adapter.Plans.Contracts;

using System.Collections.Immutable;

/// <summary>
/// The people the plan is for.
/// </summary>
public sealed record Household
{
    /// <summary>
    /// Gets the household's members, in the order the person entered them.
    /// </summary>
    required public ImmutableArray<Person> People { get; init; }
}
