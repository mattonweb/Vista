namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// Gives the budget a new plan starts from: typical US figures that the onboarding wizard shows for the person to
/// change.
/// </summary>
public interface IStarterBudgets
{
    /// <summary>
    /// Gets a renter's starting budget: a paycheck for each adult in the household (the person and any spouse),
    /// the usual deductions, rent, and the usual fixed and variable expenses, each at a typical US amount.
    /// </summary>
    /// <param name="household">The household the budget is for.</param>
    /// <param name="starts">The month the budget starts in.</param>
    /// <returns>The budget.</returns>
    Budget ForRenter(Household household, BudgetMonth starts);
}
