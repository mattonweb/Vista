namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The wizard's first step: who the plan is for.
/// </summary>
internal sealed partial class HouseholdStepViewModel
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="HouseholdStepViewModel"/> class, with one row for the person
    /// making the plan.
    /// </summary>
    public HouseholdStepViewModel()
    {
        this.People = new TrackedRows<PersonRowViewModel>();
        this.People.Add(new PersonRowViewModel(HouseholdRole.Self));
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the household's members.
    /// </summary>
    public TrackedRows<PersonRowViewModel> People { get; }

    /// <summary>
    /// Gets what keeps the step from being finished, or an empty string when nothing does.
    /// </summary>
    public string Problem
    {
        get
        {
            int selves = this.People.Items.Count(row => row.Role.Value == HouseholdRole.Self);
            if (selves != 1)
            {
                return "Mark exactly one person as Me: the person this plan belongs to.";
            }

            return this.People.Items.Select(row => row.Problem).FirstOrDefault(problem => problem.Length > 0)
                ?? string.Empty;
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Replaces the rows with a household's members.
    /// </summary>
    /// <param name="household">The household.</param>
    public void Load(Household household)
    {
        ArgumentNullException.ThrowIfNull(household);
        this.People.Clear();
        foreach (Person person in household.People)
        {
            this.People.Add(new PersonRowViewModel(person));
        }
    }

    /// <summary>
    /// Gets the household as the plan holds it.
    /// </summary>
    /// <returns>The household; <see langword="null"/> while <see cref="Problem"/> says what is missing.</returns>
    public Household? ToHousehold()
    {
        if (this.Problem.Length > 0)
        {
            return null;
        }

        ImmutableArray<Person> people = [.. this.People.Items.Select(row => row.ToPerson()).OfType<Person>()];
        return new Household { People = people };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Adds a row for another member: a spouse when there is none yet, otherwise a child.
    /// </summary>
    [RelayCommand]
    private void AddPerson()
    {
        bool hasSpouse = this.People.Items.Any(row => row.Role.Value == HouseholdRole.Spouse);
        this.People.Add(new PersonRowViewModel(hasSpouse ? HouseholdRole.Child : HouseholdRole.Spouse));
    }

    /// <summary>
    /// Removes a member's row.
    /// </summary>
    /// <param name="row">The row.</param>
    [RelayCommand]
    private void RemovePerson(PersonRowViewModel row)
    {
        this.People.Remove(row);
    }

    #endregion Private Methods
}
