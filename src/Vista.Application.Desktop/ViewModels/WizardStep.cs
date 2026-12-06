namespace Vista.Application.Desktop.ViewModels;

/// <summary>
/// The onboarding wizard's steps, in the order it shows them.
/// </summary>
internal enum WizardStep
{
    /// <summary>
    /// Who the plan is for.
    /// </summary>
    Household,

    /// <summary>
    /// The paychecks and their deductions.
    /// </summary>
    Income,

    /// <summary>
    /// Whether the household rents or owns, and the rent.
    /// </summary>
    Housing,

    /// <summary>
    /// The fixed expenses.
    /// </summary>
    FixedExpenses,

    /// <summary>
    /// The variable expenses.
    /// </summary>
    VariableExpenses,

    /// <summary>
    /// The budget's summary, before it is saved.
    /// </summary>
    Review,
}
