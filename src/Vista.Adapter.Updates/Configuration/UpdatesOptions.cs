namespace Vista.Adapter.Updates.Configuration;

using System;

/// <summary>
/// What the updates adapter needs from the host: the GitHub repository whose releases hold Vista's updates.
/// </summary>
public sealed record UpdatesOptions
{
    /// <summary>
    /// Gets the repository's address, such as <c>https://github.com/owner/name</c>. Only its full releases are read,
    /// never its prereleases.
    /// </summary>
    required public Uri Repository { get; init; }
}
