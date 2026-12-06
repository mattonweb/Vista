namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// One expense in a budget: what it is, what one payment costs, and how often it comes due. Amounts are in today's
/// dollars.
/// </summary>
public sealed record BudgetLine
{
    /// <summary>
    /// Gets the expense's name, such as Groceries.
    /// </summary>
    required public LineName Name { get; init; }

    /// <summary>
    /// Gets the amount of one payment.
    /// </summary>
    required public Money Amount { get; init; }

    /// <summary>
    /// Gets how often the payment comes due.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }
}
