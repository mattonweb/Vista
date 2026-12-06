namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One deduction of a set dollar amount, as the wizard's income step edits it. CommunityToolkit.Mvvm's source
/// generator requires the partial properties, which the screen binds both ways.
/// </summary>
internal sealed partial class FixedDeductionRowViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FixedDeductionRowViewModel"/> class, for a deduction not yet
    /// entered. It starts as a benefit taken every two weeks, the most common pay period.
    /// </summary>
    public FixedDeductionRowViewModel()
    {
        this.Name = string.Empty;
        this.Kind = Choices.For(DeductionKind.Benefit);
        this.Frequency = Choices.For(PaymentFrequency.EveryTwoWeeks);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FixedDeductionRowViewModel"/> class, for a deduction the budget
    /// holds.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    public FixedDeductionRowViewModel(FixedDeduction deduction)
    {
        ArgumentNullException.ThrowIfNull(deduction);
        this.Name = deduction.Name.Value;
        this.Kind = Choices.For(deduction.Kind);
        this.Amount = deduction.Amount.Dollars;
        this.Frequency = Choices.For(deduction.Frequency);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets or sets the deduction's name.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial string Name { get; set; }

    /// <summary>
    /// Gets or sets what the deduction is for.
    /// </summary>
    [ObservableProperty]
    public partial Choice<DeductionKind> Kind { get; set; }

    /// <summary>
    /// Gets or sets the amount taken each time, in dollars, as the number box holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial decimal? Amount { get; set; }

    /// <summary>
    /// Gets or sets how often it is taken.
    /// </summary>
    [ObservableProperty]
    public partial Choice<PaymentFrequency> Frequency { get; set; }

    /// <summary>
    /// Gets what keeps the deduction from being part of the budget, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return "Enter a name for each set-amount deduction.";
            }

            return this.Amount is null or < 0m
                ? $"Enter an amount for {this.Name.Trim()}, or 0 if you have none."
                : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the deduction as the budget holds it.
    /// </summary>
    /// <returns>The deduction; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public FixedDeduction? ToFixedDeduction()
    {
        decimal? amount = this.Amount;
        if (this.Problem.Length > 0 || amount is null)
        {
            return null;
        }

        return new FixedDeduction
        {
            Name = new LineName(this.Name.Trim()),
            Kind = this.Kind.Value,
            Amount = new Money(amount.Value),
            Frequency = this.Frequency.Value,
        };
    }

    #endregion Public Methods
}
