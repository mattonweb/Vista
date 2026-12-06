namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One deduction from gross pay, as the wizard's income step edits it. CommunityToolkit.Mvvm's source generator
/// requires the partial properties, which the screen binds both ways.
/// </summary>
internal sealed partial class DeductionRowViewModel : ObservableObject
{
    /// <summary>
    /// The highest rate a deduction can have: all of gross pay.
    /// </summary>
    private const decimal HighestRate = 100m;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DeductionRowViewModel"/> class, for a deduction not yet entered.
    /// </summary>
    public DeductionRowViewModel()
    {
        this.Name = string.Empty;
        this.Kind = Choices.For(DeductionKind.Savings);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DeductionRowViewModel"/> class, for a deduction the budget holds.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    public DeductionRowViewModel(Deduction deduction)
    {
        ArgumentNullException.ThrowIfNull(deduction);
        this.Name = deduction.Name.Value;
        this.Kind = Choices.For(deduction.Kind);
        this.Rate = deduction.Rate.Percent;
        this.Earner = deduction.Earner;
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
    /// Gets or sets the share of gross pay deducted, as a percentage, as the number box holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial decimal? Rate { get; set; }

    /// <summary>
    /// Gets or sets the earner whose paychecks the deduction is taken from; <see langword="null"/> for every paycheck.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TakenFrom))]
    public partial PersonName? Earner { get; set; }

    /// <summary>
    /// Gets or sets the entry for the paychecks the deduction is taken from. Setting it to <see langword="null"/>
    /// changes nothing: a drop-down list clears its entry so when its list of earners is replaced.
    /// </summary>
    public Choice<PersonName?>? TakenFrom
    {
        get => Choices.PayFrom(this.Earner);
        set
        {
            if (value is not null)
            {
                this.Earner = value.Value;
            }
        }
    }

    /// <summary>
    /// Gets what keeps the deduction from being part of the budget, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return "Enter a name for each deduction.";
            }

            return this.Rate is null or < 0m or > HighestRate
                ? $"Enter a rate from 0 to 100 percent for {this.Name.Trim()}."
                : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the deduction as the budget holds it.
    /// </summary>
    /// <returns>The deduction; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Deduction? ToDeduction()
    {
        decimal? rate = this.Rate;
        if (this.Problem.Length > 0 || rate is null)
        {
            return null;
        }

        return new Deduction
        {
            Name = new LineName(this.Name.Trim()),
            Kind = this.Kind.Value,
            Rate = new Percentage(rate.Value),
            Earner = this.Earner,
        };
    }

    /// <summary>
    /// Shows the paychecks the deduction is taken from again, after the list of earners it is chosen from changes.
    /// </summary>
    public void ShowTakenFrom()
    {
        this.OnPropertyChanged(nameof(this.TakenFrom));
    }

    #endregion Public Methods
}
