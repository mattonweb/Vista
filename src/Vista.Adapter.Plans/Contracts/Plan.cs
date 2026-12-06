namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// A household's financial plan, as one plan file holds it. In this first phase a plan has one budget; scenarios and
/// budgets for later phases of life arrive in later phases of Vista.
/// </summary>
public sealed record Plan
{
    /// <summary>
    /// Gets the people the plan is for.
    /// </summary>
    required public Household Household { get; init; }

    /// <summary>
    /// Gets the plan's monthly budget.
    /// </summary>
    required public Budget Budget { get; init; }
}
