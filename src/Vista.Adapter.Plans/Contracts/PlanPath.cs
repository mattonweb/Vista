namespace Vista.Adapter.Plans.Contracts;

using System;
using System.IO;

/// <summary>
/// The fully qualified path of a plan file, where the person chose to keep it. It is never inside the repository.
/// </summary>
public readonly record struct PlanPath
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlanPath"/> class.
    /// </summary>
    /// <param name="value">The file's fully qualified path.</param>
    /// <exception cref="ArgumentException">The path is blank or not fully qualified.</exception>
    public PlanPath(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (!Path.IsPathFullyQualified(value))
        {
            throw new ArgumentException("The path must be fully qualified.", nameof(value));
        }

        this.Value = value;
    }

    /// <summary>
    /// Gets the file's fully qualified path.
    /// </summary>
    public string Value { get; }
}
