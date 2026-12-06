namespace Vista.Adapter.Plans.Contracts;

using System;

/// <summary>
/// The name a household member goes by in the plan, such as Alex.
/// </summary>
public readonly record struct PersonName
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PersonName"/> class.
    /// </summary>
    /// <param name="value">The name, which is not blank and has no space at either end.</param>
    /// <exception cref="ArgumentException">The name is blank or has space at either end.</exception>
    public PersonName(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value.Trim().Length != value.Length)
        {
            throw new ArgumentException("The name must not start or end with a space.", nameof(value));
        }

        this.Value = value;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Value { get; }
}
