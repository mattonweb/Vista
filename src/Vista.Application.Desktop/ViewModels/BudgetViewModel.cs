namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The open plan, as the budget page shows it: its name, who it is for, when its budget starts, and the budget's
/// summary.
/// </summary>
internal sealed class BudgetViewModel
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetViewModel"/> class.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="path">The plan's file.</param>
    /// <param name="summary">The summary of the plan's budget.</param>
    public BudgetViewModel(Plan plan, PlanPath path, BudgetSummary summary)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(summary);
        this.Plan = plan;
        this.Location = path;
        this.Summary = new SummaryViewModel(summary);
        this.Name = Path.GetFileNameWithoutExtension(path.Value);
        this.Household = string.Join(", ", plan.Household.People.Select(person => person.Name.Value));
        BudgetMonth starts = plan.Budget.Starts;
        DateOnly firstDay = new DateOnly(starts.Year, starts.Month, 1);
        this.Starts = "Monthly budget from " + firstDay.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("en-US"));
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the plan.
    /// </summary>
    public Plan Plan { get; }

    /// <summary>
    /// Gets the plan's file.
    /// </summary>
    public PlanPath Location { get; }

    /// <summary>
    /// Gets the plan's name: its file's name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the household's names.
    /// </summary>
    public string Household { get; }

    /// <summary>
    /// Gets when the budget starts, in a phrase.
    /// </summary>
    public string Starts { get; }

    /// <summary>
    /// Gets the budget's summary.
    /// </summary>
    public SummaryViewModel Summary { get; }

    #endregion Properties
}
