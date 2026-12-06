namespace Vista.Adapter.Plans.Entities;

using System.Text.Json.Serialization;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// A deduction from gross pay, as a plan file holds one.
/// </summary>
internal sealed record DeductionEntry
{
    /// <summary>
    /// Gets the deduction's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets what the deduction is for.
    /// </summary>
    required public DeductionKind Kind { get; init; }

    /// <summary>
    /// Gets the share of gross pay deducted, as a percentage.
    /// </summary>
    required public decimal Rate { get; init; }

    /// <summary>
    /// Gets the name of the earner whose paychecks it is taken from; <see langword="null"/>, and left out of the file,
    /// when it is taken from every paycheck. Format 1 gained it after files were first written, so it is optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Earner { get; init; }
}
