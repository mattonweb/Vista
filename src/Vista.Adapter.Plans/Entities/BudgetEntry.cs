namespace Vista.Adapter.Plans.Entities;

using System.Collections.Immutable;

/// <summary>
/// A budget, as a plan file holds one.
/// </summary>
internal sealed record BudgetEntry
{
    /// <summary>
    /// Gets the month the budget starts in, written as <c>yyyy-MM</c>.
    /// </summary>
    required public string Starts { get; init; }

    /// <summary>
    /// Gets the household's paychecks.
    /// </summary>
    required public ImmutableArray<PaycheckEntry> Paychecks { get; init; }

    /// <summary>
    /// Gets the deductions from gross pay.
    /// </summary>
    required public ImmutableArray<DeductionEntry> Deductions { get; init; }

    /// <summary>
    /// Gets the deductions of a set dollar amount. Not required: format 1 gained this list after its first files were
    /// written, and a file that leaves it out has none.
    /// </summary>
    public ImmutableArray<FixedDeductionEntry> FixedDeductions { get; init; }

    /// <summary>
    /// Gets the household's home and its payment.
    /// </summary>
    required public HousingEntry Housing { get; init; }

    /// <summary>
    /// Gets the fixed expenses, apart from housing.
    /// </summary>
    required public ImmutableArray<LineEntry> FixedExpenses { get; init; }

    /// <summary>
    /// Gets the variable expenses.
    /// </summary>
    required public ImmutableArray<LineEntry> VariableExpenses { get; init; }
}
