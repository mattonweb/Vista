namespace Vista.Application.Desktop.DTOs;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// What the wizard keeps from where it started: the plan's file, and the month its budget starts.
/// </summary>
internal sealed record WizardOrigin
{
    /// <summary>
    /// Gets the plan's file when the wizard is changing an open plan; <see langword="null"/> for a new plan, whose
    /// file the person chooses at Finish.
    /// </summary>
    required public PlanPath? Location { get; init; }

    /// <summary>
    /// Gets the month the budget starts in: this month for a new plan.
    /// </summary>
    required public BudgetMonth Starts { get; init; }
}
