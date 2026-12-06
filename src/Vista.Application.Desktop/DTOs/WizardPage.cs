namespace Vista.Application.Desktop.DTOs;

/// <summary>
/// What the wizard shows for one step: its title, its introduction, its place among the steps, and which step's form
/// is visible.
/// </summary>
internal sealed record WizardPage
{
    /// <summary>
    /// Gets the step's title.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets the sentences under the title that say what the step asks for.
    /// </summary>
    required public string Introduction { get; init; }

    /// <summary>
    /// Gets the step's place among the steps, such as Step 2 of 6.
    /// </summary>
    required public string Position { get; init; }

    /// <summary>
    /// Gets a value indicating whether the household form shows.
    /// </summary>
    public bool IsHousehold { get; init; }

    /// <summary>
    /// Gets a value indicating whether the income form shows.
    /// </summary>
    public bool IsIncome { get; init; }

    /// <summary>
    /// Gets a value indicating whether the housing form shows.
    /// </summary>
    public bool IsHousing { get; init; }

    /// <summary>
    /// Gets a value indicating whether the fixed expenses form shows.
    /// </summary>
    public bool IsFixedExpenses { get; init; }

    /// <summary>
    /// Gets a value indicating whether the variable expenses form shows.
    /// </summary>
    public bool IsVariableExpenses { get; init; }

    /// <summary>
    /// Gets a value indicating whether the review shows.
    /// </summary>
    public bool IsReview { get; init; }
}
