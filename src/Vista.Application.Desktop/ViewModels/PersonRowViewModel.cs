namespace Vista.Application.Desktop.ViewModels;

using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// One household member, as the wizard's household step edits them. CommunityToolkit.Mvvm's source generator requires
/// the partial properties, which the screen binds both ways.
/// </summary>
internal sealed partial class PersonRowViewModel : ObservableObject
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="PersonRowViewModel"/> class, for a member not yet entered.
    /// </summary>
    /// <param name="role">The member's place in the household.</param>
    public PersonRowViewModel(HouseholdRole role)
    {
        this.Name = string.Empty;
        this.Role = Choices.For(role);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PersonRowViewModel"/> class, for a member the plan holds.
    /// </summary>
    /// <param name="person">The member.</param>
    public PersonRowViewModel(Person person)
    {
        ArgumentNullException.ThrowIfNull(person);
        this.Name = person.Name.Value;
        this.BirthDate = person.BirthDate.ToDateTime(TimeOnly.MinValue);
        this.Role = Choices.For(person.Role);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets or sets the name the member goes by.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial string Name { get; set; }

    /// <summary>
    /// Gets or sets the member's date of birth, as the date picker holds it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Problem))]
    public partial DateTime? BirthDate { get; set; }

    /// <summary>
    /// Gets or sets the member's place in the household.
    /// </summary>
    [ObservableProperty]
    public partial Choice<HouseholdRole> Role { get; set; }

    /// <summary>
    /// Gets what keeps the member from being part of the plan, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return "Enter a name for each person.";
            }

            return this.BirthDate is null ? $"Enter {this.Name.Trim()}'s date of birth." : string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the member as the plan holds them.
    /// </summary>
    /// <returns>The member; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Person? ToPerson()
    {
        DateTime? birthDate = this.BirthDate;
        if (this.Problem.Length > 0 || birthDate is null)
        {
            return null;
        }

        return new Person
        {
            Name = new PersonName(this.Name.Trim()),
            BirthDate = DateOnly.FromDateTime(birthDate.Value),
            Role = this.Role.Value,
        };
    }

    #endregion Public Methods
}
