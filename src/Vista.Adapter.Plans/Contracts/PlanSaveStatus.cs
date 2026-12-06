namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// How saving a plan file went.
/// </summary>
public enum PlanSaveStatus
{
    /// <summary>
    /// The plan is on disk.
    /// </summary>
    Saved,

    /// <summary>
    /// The file could not be written, and whatever was at the path before is still there.
    /// </summary>
    Failed,
}
