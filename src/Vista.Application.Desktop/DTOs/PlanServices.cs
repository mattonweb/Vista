namespace Vista.Application.Desktop.DTOs;

using System;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The plans adapter's services and the clock, which the window's view models take together.
/// </summary>
internal sealed record PlanServices
{
    /// <summary>
    /// Gets what works out a budget's summary.
    /// </summary>
    required public IBudgetCalculator Calculator { get; init; }

    /// <summary>
    /// Gets what gives a new plan's starting budget.
    /// </summary>
    required public IStarterBudgets Starters { get; init; }

    /// <summary>
    /// Gets what reads and writes plan files.
    /// </summary>
    required public IPlanFiles Files { get; init; }

    /// <summary>
    /// Gets the clock, which says the month a new budget starts in.
    /// </summary>
    required public TimeProvider Clock { get; init; }
}
