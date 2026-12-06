namespace Vista.Application.Desktop.DTOs;

using Vista.Application.Desktop.ViewModels;

/// <summary>
/// Which line of a budget a row of its details shows: the line's kind, and its place in the budget's list of that
/// kind.
/// </summary>
internal sealed record LineRef
{
    /// <summary>
    /// Gets the line's kind.
    /// </summary>
    required public LineKind Kind { get; init; }

    /// <summary>
    /// Gets the line's place in the budget's list of its kind, counted from 0.
    /// </summary>
    required public int Index { get; init; }
}
