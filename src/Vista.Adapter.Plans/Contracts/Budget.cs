namespace Vista.Adapter.Plans.Contracts;

using System.Collections.Immutable;

/// <summary>
/// A monthly budget, from the month it starts: income, housing, and the fixed and variable expenses. Amounts are in
/// today's dollars.
/// </summary>
public sealed record Budget
{
    /// <summary>
    /// Gets the month the budget starts in.
    /// </summary>
    required public BudgetMonth Starts { get; init; }

    /// <summary>
    /// Gets the household's income.
    /// </summary>
    required public Income Income { get; init; }

    /// <summary>
    /// Gets the household's home and its payment.
    /// </summary>
    required public Housing Housing { get; init; }

    /// <summary>
    /// Gets the expenses that cost about the same every time, apart from housing: utilities, insurance, loans.
    /// </summary>
    required public ImmutableArray<BudgetLine> FixedExpenses { get; init; }

    /// <summary>
    /// Gets the expenses that change from month to month: groceries, dining, fuel.
    /// </summary>
    required public ImmutableArray<BudgetLine> VariableExpenses { get; init; }
}
