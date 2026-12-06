namespace Vista.Application.Desktop.ViewModels;

using System.Threading.Tasks;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The window's file dialogs, which the view models ask for.
/// </summary>
internal interface IWindowServices
{
    /// <summary>
    /// Asks the person which plan file to open.
    /// </summary>
    /// <returns>The file; <see langword="null"/> when they cancel.</returns>
    Task<PlanPath?> PickPlanAsync();

    /// <summary>
    /// Asks the person where to save a new plan file.
    /// </summary>
    /// <param name="suggestedName">The file name to suggest, without its extension.</param>
    /// <returns>The file; <see langword="null"/> when they cancel.</returns>
    Task<PlanPath?> PickSaveTargetAsync(string suggestedName);
}
