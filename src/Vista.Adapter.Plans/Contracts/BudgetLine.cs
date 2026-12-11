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

    /// <summary>
    /// Gets a month a quarterly, twice-a-year or yearly payment comes due; the others follow at its frequency, every
    /// three, six or twelve months. <see langword="null"/> spreads the payment evenly over the year. A payment made
    /// monthly or more often has no due month, and one set on it is ignored.
    /// </summary>
    public MonthOfYear? DueMonth { get; init; }

    /// <summary>
    /// Gets the first month the expense is paid, such as the month a new loan's payments begin;
    /// <see langword="null"/> when it is already being paid when the budget starts.
    /// </summary>
    public BudgetMonth? FirstMonth { get; init; }

    /// <summary>
    /// Gets the last month the expense is paid, such as the month a loan is paid off; <see langword="null"/> when it
    /// has no end. A line whose last month comes before its first is never paid.
    /// </summary>
    public BudgetMonth? LastMonth { get; init; }

    /// <summary>
    /// Gets whether the expense is a need or a want. The housing payment is always counted as a need, whatever it
    /// holds here.
    /// </summary>
    required public Necessity Necessity { get; init; }
}
