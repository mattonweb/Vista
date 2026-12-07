namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// One of the wizard's expense steps: the fixed expenses, or the variable ones.
/// </summary>
internal sealed partial class ExpenseListViewModel
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpenseListViewModel"/> class, with no expenses.
    /// </summary>
    /// <param name="usual">Whether an expense added to the list starts as a need or a want.</param>
    public ExpenseListViewModel(Necessity usual)
    {
        this.Expenses = new TrackedRows<ExpenseRowViewModel>();
        this.Usual = usual;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the expenses.
    /// </summary>
    public TrackedRows<ExpenseRowViewModel> Expenses { get; }

    /// <summary>
    /// Gets whether an expense added to the list starts as a need or a want.
    /// </summary>
    public Necessity Usual { get; }

    /// <summary>
    /// Gets what keeps the step from being finished, or an empty string when nothing does.
    /// </summary>
    public string Problem =>
        this.Expenses.Items.Select(row => row.Problem).FirstOrDefault(problem => problem.Length > 0) ?? string.Empty;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Replaces the rows with a budget's expenses.
    /// </summary>
    /// <param name="lines">The expenses.</param>
    public void Load(ImmutableArray<BudgetLine> lines)
    {
        this.Expenses.Clear();
        foreach (BudgetLine line in lines)
        {
            this.Expenses.Add(new ExpenseRowViewModel(line));
        }
    }

    /// <summary>
    /// Gets the expenses as the budget holds them.
    /// </summary>
    /// <returns>The expenses; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public ImmutableArray<BudgetLine>? ToLines()
    {
        if (this.Problem.Length > 0)
        {
            return null;
        }

        return [.. this.Expenses.Items.Select(row => row.ToLine()).OfType<BudgetLine>()];
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Adds a row for another expense.
    /// </summary>
    [RelayCommand]
    private void AddExpense()
    {
        this.Expenses.Add(new ExpenseRowViewModel(this.Usual));
    }

    /// <summary>
    /// Removes an expense's row.
    /// </summary>
    /// <param name="row">The row.</param>
    [RelayCommand]
    private void RemoveExpense(ExpenseRowViewModel row)
    {
        this.Expenses.Remove(row);
    }

    #endregion Private Methods
}
