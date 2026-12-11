namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.DTOs;

/// <summary>
/// The open plan, as the budget page shows it: its name, who it is for and when its budget starts, over a short report
/// of the budget. The report's cards open the details, which give the budget line by line; a line's pencil opens an
/// editor, and each change is saved to the plan's file at once.
/// </summary>
internal sealed partial class BudgetViewModel : ObservableObject
{
    private readonly PlanServices _services;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetViewModel"/> class.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="path">The plan's file.</param>
    /// <param name="summary">The summary of the plan's budget.</param>
    /// <param name="services">The plans adapter's services, which work out and save each change.</param>
    public BudgetViewModel(Plan plan, PlanPath path, BudgetSummary summary, PlanServices services)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(summary);
        ArgumentNullException.ThrowIfNull(services);
        this._services = services;
        this.Plan = plan;
        this.Location = path;
        this.Summary = new SummaryViewModel(summary, plan.Budget);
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
    /// Gets the plan, as last saved.
    /// </summary>
    [ObservableProperty]
    public partial Plan Plan { get; private set; }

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
    /// Gets the budget's details: every line, each with a pencil to edit it.
    /// </summary>
    [ObservableProperty]
    public partial SummaryViewModel Summary { get; private set; }

    /// <summary>
    /// Gets the budget summed up as a short report.
    /// </summary>
    [ObservableProperty]
    public partial ReportViewModel Report { get; private set; }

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

    /// <summary>
    /// Gets the editor open over the details; <see langword="null"/> when none is.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorShown))]
    [NotifyCanExecuteChangedFor(nameof(SaveEditCommand), nameof(RemoveEditCommand))]
    public partial LineEditorViewModel? Editor { get; private set; }

    /// <summary>
    /// Gets a value indicating whether an editor is open.
    /// </summary>
    public bool IsEditorShown => this.Editor is not null;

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
        this.Editor = null;
        this.IsDetailsShown = false;
    }

    /// <summary>
    /// Opens the editor on a line of the budget.
    /// </summary>
    /// <param name="line">The line.</param>
    [RelayCommand]
    private void EditLine(LineRef line)
    {
        Budget budget = this.Plan.Budget;
        ObservableObject row = BudgetEdits.RowFor(budget, line);
        this.Open(new LineEditorViewModel(line.Kind, line, row, this.PayFrom(), budget.Starts));
    }

    /// <summary>
    /// Opens the editor on a new line.
    /// </summary>
    /// <param name="kind">The kind of line.</param>
    [RelayCommand]
    private void AddLine(LineKind kind)
    {
        ObservableObject row = BudgetEdits.NewRow(kind);
        this.Open(new LineEditorViewModel(kind, null, row, this.PayFrom(), this.Plan.Budget.Starts));
    }

    /// <summary>
    /// Saves the editor's line to the budget and the plan's file.
    /// </summary>
    /// <returns>A task that completes when the plan is saved, or the editor says why not.</returns>
    [RelayCommand(CanExecute = nameof(CanSaveEdit))]
    private async Task SaveEditAsync()
    {
        LineEditorViewModel? editor = this.Editor;
        Budget? budget = editor is null ? null : BudgetEdits.Apply(this.Plan.Budget, editor.Kind, editor.Line, editor.Row);
        if (editor is null || budget is null)
        {
            return;
        }

        await this.SaveAsync(budget, editor).ConfigureAwait(true);
    }

    /// <summary>
    /// Gets whether the editor's fields make a complete line.
    /// </summary>
    /// <returns><see langword="true"/> when the line can be saved.</returns>
    private bool CanSaveEdit()
    {
        return this.Editor is { IsComplete: true };
    }

    /// <summary>
    /// Removes the editor's line from the budget and saves the plan's file.
    /// </summary>
    /// <returns>A task that completes when the plan is saved, or the editor says why not.</returns>
    [RelayCommand(CanExecute = nameof(CanRemoveEdit))]
    private async Task RemoveEditAsync()
    {
        LineEditorViewModel? editor = this.Editor;
        if (editor?.Line is not LineRef line)
        {
            return;
        }

        string problem = BudgetEdits.RemoveProblem(this.Plan.Budget, line);
        if (problem.Length > 0)
        {
            editor.SaveProblem = problem;
            return;
        }

        await this.SaveAsync(BudgetEdits.Remove(this.Plan.Budget, line), editor).ConfigureAwait(true);
    }

    /// <summary>
    /// Gets whether the editor's line can be removed.
    /// </summary>
    /// <returns><see langword="true"/> when it can.</returns>
    private bool CanRemoveEdit()
    {
        return this.Editor is { CanRemove: true };
    }

    /// <summary>
    /// Closes the editor without changing the budget.
    /// </summary>
    [RelayCommand]
    private void CancelEdit()
    {
        this.Editor = null;
    }

    /// <summary>
    /// Opens an editor, and keeps its Save button in step with its fields.
    /// </summary>
    /// <param name="editor">The editor.</param>
    private void Open(LineEditorViewModel editor)
    {
        editor.Changed += (sender, e) => this.SaveEditCommand.NotifyCanExecuteChanged();
        this.Editor = editor;
    }

    /// <summary>
    /// Gets the paychecks a deduction can be taken from: all pay, then each earner once.
    /// </summary>
    /// <returns>The entries.</returns>
    private IReadOnlyList<Choice<PersonName?>> PayFrom()
    {
        return
        [
            Choices.PayFrom(null),
            .. this.Plan.Budget.Income.Paychecks
                .Select(paycheck => paycheck.Earner)
                .Distinct()
                .Select(earner => Choices.PayFrom(earner)),
        ];
    }

    /// <summary>
    /// Saves the plan with a changed budget to its file and shows the change; when the file cannot be written, keeps
    /// the plan as it was and says so in the editor.
    /// </summary>
    /// <param name="budget">The changed budget.</param>
    /// <param name="editor">The editor that made the change.</param>
    /// <returns>A task that completes when the plan is saved, or the editor says why not.</returns>
    private async Task SaveAsync(Budget budget, LineEditorViewModel editor)
    {
        Plan plan = new Plan { Household = this.Plan.Household, Budget = budget };
        PlanSaveStatus status = await this._services.Files.SaveAsync(this.Location, plan).ConfigureAwait(true);
        if (status != PlanSaveStatus.Saved)
        {
            editor.SaveProblem = $"Vista could not save the plan to {this.Location.Value}. Choose Save to try again.";
            return;
        }

        BudgetSummary summary = this._services.Calculator.Summarize(budget);
        this.Plan = plan;
        this.Summary = new SummaryViewModel(summary, budget);
        this.Report = new ReportViewModel(summary);
        this.Editor = null;
    }

    #endregion Private Methods
}
