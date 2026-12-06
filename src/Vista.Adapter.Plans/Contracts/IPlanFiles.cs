namespace Vista.Adapter.Plans.Contracts;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Reads and writes plan files: JSON documents, by convention named <c>*.vista</c>, kept wherever the person chooses.
/// </summary>
public interface IPlanFiles
{
    /// <summary>
    /// Reads a plan file.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <param name="cancellationToken">A token that cancels the read.</param>
    /// <returns>The plan, or why there is none.</returns>
    Task<PlanOpening> OpenAsync(PlanPath path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes a plan file. The file is written beside its final name and then moved over it, so a failure part-way
    /// leaves whatever was there before.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">A token that cancels the write before the file is replaced.</param>
    /// <returns>Whether the plan is on disk.</returns>
    Task<PlanSaveStatus> SaveAsync(PlanPath path, Plan plan, CancellationToken cancellationToken = default);
}
