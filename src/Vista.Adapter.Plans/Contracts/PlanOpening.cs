namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// The outcome of opening a plan file: the plan, or why there is none.
/// </summary>
public sealed record PlanOpening
{
    /// <summary>
    /// Gets how opening the file went.
    /// </summary>
    required public PlanOpenStatus Status { get; init; }

    /// <summary>
    /// Gets the plan when <see cref="Status"/> is <see cref="PlanOpenStatus.Opened"/>; otherwise
    /// <see langword="null"/>.
    /// </summary>
    public Plan? Plan { get; init; }
}
