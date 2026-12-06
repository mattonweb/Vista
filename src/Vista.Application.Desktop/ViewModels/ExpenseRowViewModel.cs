namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One expense, as the wizard's expense steps edit it. CommunityToolkit.Mvvm's source generator requires the partial
/// properties, which the screen binds both ways.
/// </summary>
internal sealed partial class ExpenseRowViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpenseRowViewModel"/> class, for an expense not yet entered.
    /// </summary>
    public ExpenseRowViewModel()
    {
        this.Name = string.Empty;
        this.Frequency = Choices.For(PaymentFrequency.Monthly);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpenseRowViewModel"/> class, for an expense the budget holds.
    /// </summary>
    /// <param name="line">The expense.</param>
    public ExpenseRowViewModel(BudgetLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        this.Name = line.Name.Value;
        this.Amount = line.Amount.Dollars;
        this.Frequency = Choices.For(line.Frequency);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets or sets the expense's name.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial string Name { get; set; }

    /// <summary>
    /// Gets or sets one payment, in dollars, as the number box holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial decimal? Amount { get; set; }

    /// <summary>
    /// Gets or sets how often the payment comes due.
    /// </summary>
    [ObservableProperty]
    public partial Choice<PaymentFrequency> Frequency { get; set; }

    /// <summary>
    /// Gets what keeps the expense from being part of the budget, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return "Enter a name for each expense.";
            }

            return this.Amount is null or < 0m
                ? $"Enter an amount for {this.Name.Trim()}, or 0 if you have none."
                : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the expense as the budget holds it.
    /// </summary>
    /// <returns>The expense; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public BudgetLine? ToLine()
    {
        decimal? amount = this.Amount;
        if (this.Problem.Length > 0 || amount is null)
        {
            return null;
        }

        return new BudgetLine
        {
            Name = new LineName(this.Name.Trim()),
            Amount = new Money(amount.Value),
            Frequency = this.Frequency.Value,
        };
    }

    #endregion Public Methods
}
