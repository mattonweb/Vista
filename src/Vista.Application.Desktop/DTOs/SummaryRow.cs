namespace Vista.Application.Desktop.DTOs;

/// <summary>
/// One row of a budget's summary as the screen shows it: a label, a month's and a year's worth, and a share, formatted.
/// </summary>
internal sealed record SummaryRow
{
    /// <summary>
    /// Gets the row's label.
    /// </summary>
    required public string Label { get; init; }

    /// <summary>
    /// Gets a month's worth, formatted as dollars.
    /// </summary>
    required public string Monthly { get; init; }

    /// <summary>
    /// Gets a year's worth, formatted as dollars.
    /// </summary>
    required public string Yearly { get; init; }

    /// <summary>
    /// Gets the row's share of what its section is measured against, formatted as a percentage; an empty string when
    /// the row has none.
    /// </summary>
    required public string Share { get; init; }

    /// <summary>
    /// Gets a value indicating whether the row is a total, which the screen sets in bold above a rule.
    /// </summary>
    required public bool IsTotal { get; init; }

    /// <summary>
    /// Gets the budget line the row shows, when the row can be edited; <see langword="null"/> for a total, and for
    /// every row of a summary shown only to read.
    /// </summary>
    public LineRef? Line { get; init; }

    /// <summary>
    /// Gets a value indicating whether the row can be edited.
    /// </summary>
    public bool IsEditable => this.Line is not null;
}
