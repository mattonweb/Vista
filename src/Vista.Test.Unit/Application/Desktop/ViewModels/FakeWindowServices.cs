namespace Vista.Test.Unit.Application.Desktop.ViewModels;

using System.Threading.Tasks;
using Vista.Adapter.Plans.Contracts;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Stands in for the window's file dialogs: every dialog answers with one path, as if the person chose it.
/// </summary>
internal sealed class FakeWindowServices : IWindowServices
{
    /// <summary>
    /// The path every dialog answers with.
    /// </summary>
    private readonly PlanPath _answer;

    /// <summary>
    /// Initializes a new instance of the <see cref="FakeWindowServices"/> class.
    /// </summary>
    /// <param name="answer">The path every dialog answers with.</param>
    public FakeWindowServices(PlanPath answer)
    {
        this._answer = answer;
    }

    /// <inheritdoc/>
    public Task<PlanPath?> PickPlanAsync()
    {
        return Task.FromResult<PlanPath?>(this._answer);
    }

    /// <inheritdoc/>
    public Task<PlanPath?> PickSaveTargetAsync(string suggestedName)
    {
        return Task.FromResult<PlanPath?>(this._answer);
    }
}
