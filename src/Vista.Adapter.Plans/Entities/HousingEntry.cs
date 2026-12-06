namespace Vista.Adapter.Plans.Entities;

using Vista.Adapter.Plans.Contracts;

/// <summary>
/// The household's home and its payment, as a plan file holds them.
/// </summary>
internal sealed record HousingEntry
{
    /// <summary>
    /// Gets whether the household rents or owns.
    /// </summary>
    required public HousingKind Kind { get; init; }

    /// <summary>
    /// Gets the housing payment.
    /// </summary>
    required public LineEntry Payment { get; init; }
}
