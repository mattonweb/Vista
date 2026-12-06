namespace Vista.Adapter.Plans.Contracts;

using System.Collections.Immutable;

/// <summary>
/// The household's income: its W-2 paychecks, and the deductions taken from their combined gross pay.
/// </summary>
public sealed record Income
{
    /// <summary>
    /// Gets the paychecks.
    /// </summary>
    required public ImmutableArray<Paycheck> Paychecks { get; init; }

    /// <summary>
    /// Gets the deductions, each a share of the paychecks' combined gross pay.
    /// </summary>
    required public ImmutableArray<Deduction> Deductions { get; init; }

    /// <summary>
    /// Gets the deductions of a set dollar amount, such as insurance premiums.
    /// </summary>
    required public ImmutableArray<FixedDeduction> FixedDeductions { get; init; }
}
