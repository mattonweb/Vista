namespace Vista.Application.Desktop.ViewModels;

/// <summary>
/// The groups of a budget's lines, each a card on the budget page and a section of its details.
/// </summary>
internal enum BudgetGroup
{
    /// <summary>
    /// Gross pay, its deductions and take-home pay.
    /// </summary>
    Income,

    /// <summary>
    /// The fixed expenses, housing first.
    /// </summary>
    Fixed,

    /// <summary>
    /// The variable expenses.
    /// </summary>
    Variable,
}
