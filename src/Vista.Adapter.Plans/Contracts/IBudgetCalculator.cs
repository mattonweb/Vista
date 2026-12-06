namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// Works out what a budget adds up to.
/// </summary>
public interface IBudgetCalculator
{
    /// <summary>
    /// Summarizes a budget: every paycheck and expense as a year's worth from its frequency, then a month's worth as
    /// a twelfth of that; each deduction as its rate of the combined gross pay; and the totals and the difference.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <returns>The summary.</returns>
    BudgetSummary Summarize(Budget budget);
}
