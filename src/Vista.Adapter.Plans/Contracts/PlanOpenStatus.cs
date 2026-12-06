namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// How opening a plan file went.
/// </summary>
public enum PlanOpenStatus
{
    /// <summary>
    /// The plan was read.
    /// </summary>
    Opened,

    /// <summary>
    /// There is no file at the path.
    /// </summary>
    Missing,

    /// <summary>
    /// The file could not be read: it is locked, or access to it was refused.
    /// </summary>
    Unreadable,

    /// <summary>
    /// The file is not a Vista plan, or it is damaged.
    /// </summary>
    NotAPlan,

    /// <summary>
    /// The file was written by a newer version of Vista.
    /// </summary>
    NewerFormat,
}
