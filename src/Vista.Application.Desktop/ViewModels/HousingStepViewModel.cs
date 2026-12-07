namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The wizard's housing step: whether the household rents or owns, and the rent. Only renting can be planned in this
/// phase of Vista. CommunityToolkit.Mvvm's source generator requires the partial properties, which the screen binds
/// both ways.
/// </summary>
internal sealed partial class HousingStepViewModel : ObservableObject
{
    /// <summary>
    /// The name the rent goes by in the budget.
    /// </summary>
    private const string RentName = "Rent";

    #region Properties

    /// <summary>
    /// Gets or sets a value indicating whether the household rents.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem), nameof(IsOwnerNoticeShown))]
    public partial bool IsRenting { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the household owns its home.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem), nameof(IsOwnerNoticeShown))]
    public partial bool IsOwning { get; set; }

    /// <summary>
    /// Gets or sets the monthly rent, in dollars, as the number box holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial decimal? Rent { get; set; }

    /// <summary>
    /// Gets a value indicating whether to say that owning a home cannot be planned yet.
    /// </summary>
    public bool IsOwnerNoticeShown => this.IsOwning;

    /// <summary>
    /// Gets what keeps the step from being finished, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (this.IsOwning)
            {
                return "Planning for a home you own arrives in a later phase of Vista. Choose Rent to go on.";
            }

            if (!this.IsRenting)
            {
                return "Choose whether you rent or own.";
            }

            return this.Rent is null or < 0m ? "Enter your monthly rent." : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Shows a budget's housing.
    /// </summary>
    /// <param name="housing">The housing.</param>
    public void Load(Housing housing)
    {
        ArgumentNullException.ThrowIfNull(housing);
        this.IsRenting = housing.Kind == HousingKind.Rent;
        this.IsOwning = housing.Kind == HousingKind.Own;
        this.Rent = housing.Payment.Amount.Dollars;
    }

    /// <summary>
    /// Gets the housing as the budget holds it.
    /// </summary>
    /// <returns>The housing; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Housing? ToHousing()
    {
        decimal? rent = this.Rent;
        if (this.Problem.Length > 0 || rent is null)
        {
            return null;
        }

        return new Housing
        {
            Kind = HousingKind.Rent,
            Payment = new BudgetLine
            {
                Name = new LineName(RentName),
                Amount = new Money(rent.Value),
                Frequency = PaymentFrequency.Monthly,
                Necessity = Necessity.Need,
            },
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Clears Own when Rent is chosen, so one answer stands.
    /// </summary>
    /// <param name="value">Whether Rent is chosen.</param>
    partial void OnIsRentingChanged(bool value)
    {
        if (value)
        {
            this.IsOwning = false;
        }
    }

    /// <summary>
    /// Clears Rent when Own is chosen, so one answer stands.
    /// </summary>
    /// <param name="value">Whether Own is chosen.</param>
    partial void OnIsOwningChanged(bool value)
    {
        if (value)
        {
            this.IsRenting = false;
        }
    }

    #endregion Private Methods
}
