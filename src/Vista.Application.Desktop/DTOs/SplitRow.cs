namespace Vista.Application.Desktop.DTOs;

/// <summary>
/// One part of the budget page's 50-30-20 check, needs, wants or savings, as the screen shows it, formatted.
/// </summary>
internal sealed record SplitRow
{
    /// <summary>
    /// Gets the part's name: Needs, Wants or Savings.
    /// </summary>
    required public string Label { get; init; }

    /// <summary>
    /// Gets a month's worth of the part, formatted as dollars.
    /// </summary>
    required public string Amount { get; init; }

    /// <summary>
    /// Gets the part's share of pay after tax, such as 38.1%; empty when it is less than zero.
    /// </summary>
    required public string Share { get; init; }

    /// <summary>
    /// Gets the guide's share for the part, such as guide 50%.
    /// </summary>
    required public string Guide { get; init; }

    /// <summary>
    /// Gets how much of the bar to fill, from 0 to 100: the part's share, held within the bar.
    /// </summary>
    required public double Bar { get; init; }
}
