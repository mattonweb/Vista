namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One expense, as the wizard's expense steps and the line editor edit it. CommunityToolkit.Mvvm's source generator requires the partial
/// properties, which the screen binds both ways.
/// </summary>
internal sealed partial class ExpenseRowViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpenseRowViewModel"/> class, for an expense not yet entered.
    /// </summary>
    /// <param name="necessity">
    /// Whether it starts as a need or a want: a need among the fixed expenses, a want among the variable ones.
    /// </param>
    public ExpenseRowViewModel(Necessity necessity)
    {
        this.Name = string.Empty;
        this.Frequency = Choices.For(PaymentFrequency.Monthly);
        this.DueMonth = Choices.For((MonthOfYear?)null);
        this.FirstMonth = Choices.FirstMonth(null);
        this.LastMonth = Choices.LastMonth(null);
        this.Necessity = Choices.For(necessity);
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
        this.DueMonth = Choices.For(line.DueMonth);
        this.FirstMonth = Choices.FirstMonth(line.FirstMonth);
        this.LastMonth = Choices.LastMonth(line.LastMonth);
        this.Necessity = Choices.For(line.Necessity);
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
    [NotifyPropertyChangedFor(nameof(TakesDueMonth))]
    public partial Choice<PaymentFrequency> Frequency { get; set; }

    /// <summary>
    /// Gets or sets a month the payment comes due, or none to spread it evenly. It counts only while
    /// <see cref="TakesDueMonth"/> is <see langword="true"/>; the choice is kept meanwhile, in case the person changes
    /// the frequency back.
    /// </summary>
    [ObservableProperty]
    public partial Choice<MonthOfYear?> DueMonth { get; set; }

    /// <summary>
    /// Gets or sets the first month the expense is paid, or none for one already being paid. Only the line editor
    /// shows it; the wizard keeps what the line had.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial Choice<BudgetMonth?> FirstMonth { get; set; }

    /// <summary>
    /// Gets or sets the last month the expense is paid, or none for one with no end. Only the line editor shows it;
    /// the wizard keeps what the line had.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial Choice<BudgetMonth?> LastMonth { get; set; }

    /// <summary>
    /// Gets or sets whether the expense is a need or a want. It counts only while <see cref="IsHousing"/> is
    /// <see langword="false"/>.
    /// </summary>
    [ObservableProperty]
    public partial Choice<Necessity> Necessity { get; set; }

    /// <summary>
    /// Gets a value indicating whether the row is the housing payment, which is always a need, so the screen does not
    /// ask.
    /// </summary>
    public bool IsHousing { get; init; }

    /// <summary>
    /// Gets a value indicating whether the payment can have a due month: it is quarterly, twice a year or yearly. The
    /// plans adapter places only these in their due months.
    /// </summary>
    public bool TakesDueMonth =>
        this.Frequency.Value is PaymentFrequency.Quarterly or PaymentFrequency.TwiceAYear or PaymentFrequency.Yearly;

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

            if (this.Amount is null or < 0m)
            {
                return $"Enter an amount for {this.Name.Trim()}, or 0 if you have none.";
            }

            bool endsBeforeItStarts = this.FirstMonth.Value is BudgetMonth first
                && this.LastMonth.Value is BudgetMonth last
                && last < first;
            return endsBeforeItStarts ? $"The last month of {this.Name.Trim()} comes before its first." : string.Empty;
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
            DueMonth = this.TakesDueMonth ? this.DueMonth.Value : null,
            FirstMonth = this.FirstMonth.Value,
            LastMonth = this.LastMonth.Value,
            Necessity = this.IsHousing ? Adapter.Plans.Contracts.Necessity.Need : this.Necessity.Value,
        };
    }

    #endregion Public Methods
}
