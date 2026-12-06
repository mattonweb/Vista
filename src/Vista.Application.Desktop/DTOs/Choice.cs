namespace Vista.Application.Desktop.DTOs;

using System;

/// <summary>
/// One entry in a drop-down list: a value and the words the list shows for it.
/// </summary>
/// <typeparam name="TValue">The value's type.</typeparam>
internal sealed record Choice<TValue>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Choice{TValue}"/> class.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="label">The words the list shows.</param>
    public Choice(TValue value, string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        this.Value = value;
        this.Label = label;
    }

    /// <summary>
    /// Gets the value.
    /// </summary>
    public TValue Value { get; }

    /// <summary>
    /// Gets the words the list shows.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// Gets the words the list shows, which a drop-down list displays for an entry with no template.
    /// </summary>
    /// <returns>The label.</returns>
    public override string ToString()
    {
        return this.Label;
    }
}
