namespace Vista.Adapter.Plans.Services;

using System;
using System.IO;
using System.IO.Abstractions;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Entities;

/// <summary>
/// Reads and writes plan files as indented JSON, with names in camel case and choices written as words, so a person
/// can read a plan file in any text editor.
/// </summary>
internal sealed class PlanFiles : IPlanFiles
{
    /// <summary>
    /// What a file being written is called until it is moved over the plan file.
    /// </summary>
    private const string PendingSuffix = ".saving";

    /// <summary>
    /// The plan file's JSON.
    /// </summary>
    private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    #region Private Fields

    /// <summary>
    /// The file system.
    /// </summary>
    private readonly IFileSystem _fileSystem;

    #endregion Private Fields

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="PlanFiles"/> class.
    /// </summary>
    /// <param name="fileSystem">The file system.</param>
    public PlanFiles(IFileSystem fileSystem)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);
        this._fileSystem = fileSystem;
    }

    #endregion Constructors

    #region Public Methods

    /// <inheritdoc/>
    public async Task<PlanOpening> OpenAsync(PlanPath path, CancellationToken cancellationToken = default)
    {
        if (!this._fileSystem.File.Exists(path.Value))
        {
            return new PlanOpening { Status = PlanOpenStatus.Missing };
        }

        PlanFile? file;
        try
        {
            using (Stream stream = this._fileSystem.FileStream.New(path.Value, FileMode.Open, FileAccess.Read))
            {
                file = await JsonSerializer.DeserializeAsync<PlanFile>(stream, Json, cancellationToken)
                    .ConfigureAwait(false);
            }
        }
        catch (JsonException)
        {
            return new PlanOpening { Status = PlanOpenStatus.NotAPlan };
        }
        catch (IOException)
        {
            return new PlanOpening { Status = PlanOpenStatus.Unreadable };
        }
        catch (UnauthorizedAccessException)
        {
            return new PlanOpening { Status = PlanOpenStatus.Unreadable };
        }

        return Read(file);
    }

    /// <inheritdoc/>
    public async Task<PlanSaveStatus> SaveAsync(
        PlanPath path,
        Plan plan,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plan);
        string text = JsonSerializer.Serialize(PlanFileMapper.ToFile(plan), Json);
        string pending = path.Value + PendingSuffix;
        try
        {
            await this._fileSystem.File.WriteAllTextAsync(pending, text, cancellationToken).ConfigureAwait(false);
            this._fileSystem.File.Move(pending, path.Value, overwrite: true);
            return PlanSaveStatus.Saved;
        }
        catch (IOException)
        {
            return PlanSaveStatus.Failed;
        }
        catch (UnauthorizedAccessException)
        {
            return PlanSaveStatus.Failed;
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets the plan a parsed file holds, or why it holds none.
    /// </summary>
    /// <param name="file">The parsed file; <see langword="null"/> when the file held only <c>null</c>.</param>
    /// <returns>The outcome.</returns>
    private static PlanOpening Read(PlanFile? file)
    {
        if (file is null)
        {
            return new PlanOpening { Status = PlanOpenStatus.NotAPlan };
        }

        if (file.Format > PlanFile.CurrentFormat)
        {
            return new PlanOpening { Status = PlanOpenStatus.NewerFormat };
        }

        try
        {
            return new PlanOpening { Status = PlanOpenStatus.Opened, Plan = PlanFileMapper.ToPlan(file) };
        }
        catch (ArgumentException)
        {
            return new PlanOpening { Status = PlanOpenStatus.NotAPlan };
        }
        catch (FormatException)
        {
            return new PlanOpening { Status = PlanOpenStatus.NotAPlan };
        }
    }

    #endregion Private Methods
}
