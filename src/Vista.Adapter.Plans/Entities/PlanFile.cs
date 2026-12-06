namespace Vista.Adapter.Plans.Entities;

using System.Collections.Immutable;

/// <summary>
/// The JSON shape of a plan file.
/// </summary>
internal sealed record PlanFile
{
    /// <summary>
    /// The format this version of Vista writes. A later version that changes the shape raises it, and reads every
    /// earlier one.
    /// </summary>
    public const int CurrentFormat = 1;

    /// <summary>
    /// Gets the file's format.
    /// </summary>
    required public int Format { get; init; }

    /// <summary>
    /// Gets the household's members.
    /// </summary>
    required public ImmutableArray<PersonEntry> Household { get; init; }

    /// <summary>
    /// Gets the plan's budget.
    /// </summary>
    required public BudgetEntry Budget { get; init; }
}
