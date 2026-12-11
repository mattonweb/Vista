namespace Vista.Adapter.Plans.Contracts;

using System.Collections.Immutable;

/// <summary>
/// What a budget adds up to: income less deductions, the expenses by group, and what is left over.
/// </summary>
public sealed record BudgetSummary
{
    /// <summary>
    /// Gets the paychecks' combined gross pay.
    /// </summary>
    required public BudgetAmount GrossPay { get; init; }

    /// <summary>
    /// Gets each paycheck's gross pay, in the budget's order, named for its earner, with its share of all gross pay.
    /// </summary>
    required public ImmutableArray<SummaryLine> Paychecks { get; init; }

    /// <summary>
    /// Gets each deduction's amount: the percentage deductions, then the fixed ones, each in the budget's order.
    /// </summary>
    required public ImmutableArray<SummaryLine> Deductions { get; init; }

    /// <summary>
    /// Gets gross pay less every deduction.
    /// </summary>
    required public BudgetAmount TakeHomePay { get; init; }

    /// <summary>
    /// Gets take-home pay as a share of gross pay, to a tenth of a percent; <see langword="null"/> when there is no
    /// gross pay, or the deductions take all of it.
    /// </summary>
    required public Percentage? TakeHomeShareOfGrossPay { get; init; }

    /// <summary>
    /// Gets what is set aside from pay as savings: every deduction of the savings kind, such as a 401(k), whether a
    /// share of pay or a set amount.
    /// </summary>
    required public BudgetAmount SavedFromPay { get; init; }

    /// <summary>
    /// Gets the housing payment.
    /// </summary>
    required public SummaryLine Housing { get; init; }

    /// <summary>
    /// Gets the other fixed expenses, in the budget's order.
    /// </summary>
    required public ImmutableArray<SummaryLine> FixedExpenses { get; init; }

    /// <summary>
    /// Gets the fixed expenses' total, housing included.
    /// </summary>
    required public BudgetAmount FixedTotal { get; init; }

    /// <summary>
    /// Gets the fixed expenses' total as a share of all expenses, to a tenth of a percent; <see langword="null"/> when
    /// there are no expenses.
    /// </summary>
    required public Percentage? FixedShareOfExpenses { get; init; }

    /// <summary>
    /// Gets the variable expenses, in the budget's order.
    /// </summary>
    required public ImmutableArray<SummaryLine> VariableExpenses { get; init; }

    /// <summary>
    /// Gets the variable expenses' total.
    /// </summary>
    required public BudgetAmount VariableTotal { get; init; }

    /// <summary>
    /// Gets the variable expenses' total as a share of all expenses, to a tenth of a percent; <see langword="null"/>
    /// when there are no expenses.
    /// </summary>
    required public Percentage? VariableShareOfExpenses { get; init; }

    /// <summary>
    /// Gets every expense: the fixed total and the variable total.
    /// </summary>
    required public BudgetAmount ExpenseTotal { get; init; }

    /// <summary>
    /// Gets take-home pay less every expense: what is left over, or the shortfall when it is negative.
    /// </summary>
    required public BudgetAmount Difference { get; init; }

    /// <summary>
    /// Gets how pay after tax divides between needs, wants and savings, to compare with the 50-30-20 guide.
    /// </summary>
    required public SpendingSplit Split { get; init; }

    /// <summary>
    /// Gets the housing payment as a share of gross pay, rounded to a tenth of a percent; <see langword="null"/> when
    /// there is no gross pay to compare it with.
    /// </summary>
    required public Percentage? HousingShareOfGrossPay { get; init; }

    /// <summary>
    /// Gets the budget's first twelve months, from the month it starts, each with its bills in the months they come
    /// due.
    /// </summary>
    required public ImmutableArray<MonthSummary> Months { get; init; }

    /// <summary>
    /// Gets the month of <see cref="Months"/> with the least left over; the earliest such month when several tie.
    /// </summary>
    required public MonthSummary TightestMonth { get; init; }

    /// <summary>
    /// Gets a value indicating whether the months' expenses differ from one another: a bill has a due month, or an
    /// expense starts or ends within the first twelve months.
    /// </summary>
    required public bool MonthsDiffer { get; init; }
}
