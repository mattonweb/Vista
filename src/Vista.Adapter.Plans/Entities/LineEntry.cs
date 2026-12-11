namespace Vista.Adapter.Plans.Entities;

using System.Text.Json.Serialization;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A budget line, as a plan file holds one.
/// </summary>
internal sealed record LineEntry
{
    /// <summary>
    /// Gets the line's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets one payment, in dollars.
    /// </summary>
    required public decimal Amount { get; init; }

    /// <summary>
    /// Gets how often the payment comes due.
    /// </summary>
    required public PaymentFrequency Frequency { get; init; }

    /// <summary>
    /// Gets a month the payment comes due, from 1 for January to 12 for December. Not required, and left out of the
    /// file when there is none: format 1 gained it after its first files were written, and a line without one is
    /// spread evenly over the year.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DueMonth { get; init; }

    /// <summary>
    /// Gets the first month the expense is paid, written as <c>yyyy-MM</c>. Not required, and left out of the file
    /// when there is none: format 1 gained it after its first files were written, and a line without one is already
    /// being paid when the budget starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FirstMonth { get; init; }

    /// <summary>
    /// Gets the last month the expense is paid, written as <c>yyyy-MM</c>. Not required, and left out of the file when
    /// there is none: format 1 gained it after its first files were written, and a line without one has no end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LastMonth { get; init; }

    /// <summary>
    /// Gets whether the expense is a need or a want. Not required: format 1 gained it after its first files were
    /// written, so a fixed expense without one is read as a need and a variable one as a want. The housing payment
    /// has none, since it is always a need.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Necessity? Necessity { get; init; }
}
