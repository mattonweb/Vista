namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The editor the budget page opens over its details to change, add or remove one line: the line's row of fields, the
/// paychecks a deduction can be taken from, the months an expense can start and end, and what stops the change.
/// </summary>
internal sealed partial class LineEditorViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="LineEditorViewModel"/> class.
    /// </summary>
    /// <param name="kind">The line's kind.</param>
    /// <param name="line">The line edited; <see langword="null"/> for a new line.</param>
    /// <param name="row">The row of fields, filled in from the line, or empty for a new line.</param>
    /// <param name="payFrom">The paychecks a deduction can be taken from.</param>
    /// <param name="starts">The month the budget starts, from which an expense's first and last months run.</param>
    public LineEditorViewModel(
        LineKind kind,
        LineRef? line,
        ObservableObject row,
        IReadOnlyList<Choice<PersonName?>> payFrom,
        BudgetMonth starts)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(payFrom);
        ExpenseRowViewModel? expense = row as ExpenseRowViewModel;
        this.Kind = kind;
        this.Line = line;
        this.Row = row;
        this.PayFrom = payFrom;
        this.FirstMonths = Choices.FirstMonths(starts, expense?.FirstMonth.Value);
        this.LastMonths = Choices.LastMonths(starts, expense?.LastMonth.Value);
        this.Title = line is null ? AddTitle(kind) : "Edit " + NameOf(row);
        this.SaveProblem = string.Empty;
        row.PropertyChanged += this.OnRowChanged;
    }

    #endregion Constructors

    #region Events

    /// <summary>
    /// Occurs when the row's fields change, and with them whether the line can be saved.
    /// </summary>
    public event EventHandler? Changed;

    #endregion Events

    #region Properties

    /// <summary>
    /// Gets the line's kind.
    /// </summary>
    public LineKind Kind { get; }

    /// <summary>
    /// Gets the line edited; <see langword="null"/> for a new line.
    /// </summary>
    public LineRef? Line { get; }

    /// <summary>
    /// Gets the row of fields.
    /// </summary>
    public ObservableObject Row { get; }

    /// <summary>
    /// Gets the paychecks a deduction can be taken from: all pay, or one earner's.
    /// </summary>
    public IReadOnlyList<Choice<PersonName?>> PayFrom { get; }

    /// <summary>
    /// Gets the first months an expense can be given.
    /// </summary>
    public IReadOnlyList<Choice<BudgetMonth?>> FirstMonths { get; }

    /// <summary>
    /// Gets the last months an expense can be given.
    /// </summary>
    public IReadOnlyList<Choice<BudgetMonth?>> LastMonths { get; }

    /// <summary>
    /// Gets the editor's title, such as Edit Car insurance or Add a paycheck.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets a value indicating whether the line can be removed: it is already in the budget, and is not the rent.
    /// </summary>
    public bool CanRemove => this.Line is not null && this.Kind != LineKind.Housing;

    /// <summary>
    /// Gets or sets why the last save or removal did not happen; empty when nothing stopped it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Message))]
    public partial string SaveProblem { get; set; }

    /// <summary>
    /// Gets a value indicating whether the row's fields make a complete line.
    /// </summary>
    public bool IsComplete => RowProblem(this.Row).Length == 0;

    /// <summary>
    /// Gets what the editor says under its fields: why the last save did not happen, or what the fields still need.
    /// </summary>
    public string Message => this.SaveProblem.Length > 0 ? this.SaveProblem : RowProblem(this.Row);

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Gets the title for adding a line of a kind.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The title.</returns>
    private static string AddTitle(LineKind kind)
    {
        return kind switch
        {
            LineKind.Paycheck =>
                "Add a paycheck",
            LineKind.Deduction =>
                "Add a deduction",
            LineKind.FixedDeduction =>
                "Add a set amount from pay",
            LineKind.VariableExpense =>
                "Add a variable expense",
            _ =>
                "Add a fixed expense",
        };
    }

    /// <summary>
    /// Gets the name of the line a row edits.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The name, such as Car insurance or Alex's pay.</returns>
    private static string NameOf(ObservableObject row)
    {
        return row switch
        {
            PaycheckRowViewModel paycheck =>
                paycheck.Earner + "'s pay",
            DeductionRowViewModel deduction =>
                deduction.Name,
            FixedDeductionRowViewModel deduction =>
                deduction.Name,
            ExpenseRowViewModel expense =>
                expense.Name,
            _ =>
                "line",
        };
    }

    /// <summary>
    /// Gets what a row's fields still need.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The problem; empty when the row makes a complete line.</returns>
    private static string RowProblem(ObservableObject row)
    {
        return row switch
        {
            PaycheckRowViewModel paycheck =>
                paycheck.Problem,
            DeductionRowViewModel deduction =>
                deduction.Problem,
            FixedDeductionRowViewModel deduction =>
                deduction.Problem,
            ExpenseRowViewModel expense =>
                expense.Problem,
            _ =>
                string.Empty,
        };
    }

    /// <summary>
    /// Clears the last save's problem and says the fields changed.
    /// </summary>
    /// <param name="sender">The row.</param>
    /// <param name="e">Which field.</param>
    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        this.SaveProblem = string.Empty;
        this.OnPropertyChanged(nameof(this.Message));
        this.OnPropertyChanged(nameof(this.IsComplete));
        this.Changed?.Invoke(this, EventArgs.Empty);
    }

    #endregion Private Methods
}
