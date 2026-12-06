namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The open plan, as the budget page shows it: its name, who it is for and when its budget starts, over a short report
/// of the budget. The report's cards open the details, which give the budget line by line.
/// </summary>
internal sealed partial class BudgetViewModel : ObservableObject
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
        this.Report = new ReportViewModel(summary);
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

    /// <summary>
    /// Gets the budget summed up as a short report.
    /// </summary>
    public ReportViewModel Report { get; }

    /// <summary>
    /// Gets a value indicating whether the details are shown in place of the report.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReportShown))]
    public partial bool IsDetailsShown { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the report is shown.
    /// </summary>
    public bool IsReportShown => !this.IsDetailsShown;

    /// <summary>
    /// Gets the group the details were opened at.
    /// </summary>
    [ObservableProperty]
    public partial BudgetGroup DetailsGroup { get; private set; }

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Shows the details, opened at a group.
    /// </summary>
    /// <param name="group">The group.</param>
    [RelayCommand]
    private void ShowDetails(BudgetGroup group)
    {
        this.DetailsGroup = group;
        this.IsDetailsShown = true;
    }

    /// <summary>
    /// Shows the report in place of the details.
    /// </summary>
    [RelayCommand]
    private void ShowReport()
    {
        this.IsDetailsShown = false;
    }

    #endregion Private Methods
}
