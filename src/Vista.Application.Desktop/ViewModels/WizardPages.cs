namespace Vista.Application.Desktop.ViewModels;

using System;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The words the wizard shows for each step.
/// </summary>
internal static class WizardPages
{
    /// <summary>
    /// The number of steps.
    /// </summary>
    private const int StepCount = 6;

    #region Public Methods

    /// <summary>
    /// Gets what the wizard shows for a step.
    /// </summary>
    /// <param name="step">The step.</param>
    /// <returns>The step's page.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The step is not one the wizard has.</exception>
    public static WizardPage For(WizardStep step)
    {
        return step switch
        {
            WizardStep.Household =>
                Page(step, "Who is this plan for?", "Add yourself and everyone in your household. Birth dates let Vista give each person's age at any point in the plan.") with { IsHousehold = true },
            WizardStep.Income =>
                Page(step, "Your paychecks", "Enter each paycheck's gross pay, before taxes and deductions. The deductions start at typical US rates; change them to match your pay stub, or remove any you don't have.") with { IsIncome = true },
            WizardStep.Housing =>
                Page(step, "Do you rent or own?", "The rent starts at a typical US figure; change it to yours.") with { IsHousing = true },
            WizardStep.FixedExpenses =>
                Page(step, "Fixed expenses", "Bills that cost about the same each time they come due. Each starts at a typical US figure; change it, set it to 0, or remove it, and add any that are missing. For a bill paid quarterly, twice a year or yearly, choose a month it is due to see the months it lands in. Mark each as a need or a want for the budget's 50/30/20 check.") with { IsFixedExpenses = true },
            WizardStep.VariableExpenses =>
                Page(step, "Variable expenses", "Spending that changes from month to month. Each starts at a typical US figure; change it to what you usually spend. A yearly cost such as gifts can have a month it is due. Groceries and fuel are needs; dining out and entertainment are wants.") with { IsVariableExpenses = true },
            WizardStep.Review =>
                Page(step, "Review your budget", "Every amount is shown as a month's and a year's worth. Choose Back to change anything, or Finish to save the plan as a file you keep wherever you like.") with { IsReview = true },
            _ =>
                throw new ArgumentOutOfRangeException(nameof(step), step, "The wizard has no such step."),
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets a step's page with no form shown yet.
    /// </summary>
    /// <param name="step">The step.</param>
    /// <param name="title">Its title.</param>
    /// <param name="introduction">Its introduction.</param>
    /// <returns>The page.</returns>
    private static WizardPage Page(WizardStep step, string title, string introduction)
    {
        int number = (int)step + 1;
        return new WizardPage
        {
            Title = title,
            Introduction = introduction,
            Position = $"Step {number} of {StepCount}",
        };
    }

    #endregion Private Methods
}
