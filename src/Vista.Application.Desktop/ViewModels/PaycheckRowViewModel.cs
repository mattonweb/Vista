namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One paycheck, as the wizard's income step edits it. CommunityToolkit.Mvvm's source generator requires the partial
/// properties, which the screen binds both ways.
/// </summary>
internal sealed partial class PaycheckRowViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="PaycheckRowViewModel"/> class, for a paycheck not yet entered.
    /// </summary>
    public PaycheckRowViewModel()
    {
        this.Earner = string.Empty;
        this.Frequency = Choices.For(PaymentFrequency.EveryTwoWeeks);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaycheckRowViewModel"/> class, for a paycheck the budget holds.
    /// </summary>
    /// <param name="paycheck">The paycheck.</param>
    public PaycheckRowViewModel(Paycheck paycheck)
    {
        ArgumentNullException.ThrowIfNull(paycheck);
        this.Earner = paycheck.Earner.Value;
        this.GrossPay = paycheck.GrossPay.Dollars;
        this.Frequency = Choices.For(paycheck.Frequency);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets or sets the name of the household member who earns it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial string Earner { get; set; }

    /// <summary>
    /// Gets or sets one paycheck's gross pay, in dollars, as the number box holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial decimal? GrossPay { get; set; }

    /// <summary>
    /// Gets or sets how often the paycheck arrives.
    /// </summary>
    [ObservableProperty]
    public partial Choice<PaymentFrequency> Frequency { get; set; }

    /// <summary>
    /// Gets what keeps the paycheck from being part of the budget, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.Earner))
            {
                return "Enter who earns each paycheck.";
            }

            return this.GrossPay is null or < 0m ? "Enter each paycheck's gross pay." : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the paycheck as the budget holds it.
    /// </summary>
    /// <returns>The paycheck; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Paycheck? ToPaycheck()
    {
        decimal? grossPay = this.GrossPay;
        if (this.Problem.Length > 0 || grossPay is null)
        {
            return null;
        }

        return new Paycheck
        {
            Earner = new PersonName(this.Earner.Trim()),
            GrossPay = new Money(grossPay.Value),
            Frequency = this.Frequency.Value,
        };
    }

    #endregion Public Methods
}
