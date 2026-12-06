namespace Vista.Application.Desktop.ViewModels;

/// <summary>
/// The kinds of line a budget holds, each kept in a list of its own, and each edited with its own fields.
/// </summary>
internal enum LineKind
{
    /// <summary>
    /// A paycheck: an earner's gross pay and how often it arrives.
    /// </summary>
    Paycheck,

    /// <summary>
    /// A deduction that is a share of gross pay.
    /// </summary>
    Deduction,

    /// <summary>
    /// A deduction of a set amount from each paycheck.
    /// </summary>
    FixedDeduction,

    /// <summary>
    /// The rent; a budget always has one.
    /// </summary>
    Housing,

    /// <summary>
    /// A fixed expense.
    /// </summary>
    FixedExpense,

    /// <summary>
    /// A variable expense.
    /// </summary>
    VariableExpense,
}
