namespace Vista.Application.Desktop.ViewModels;

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

/// <summary>
/// The rows of one of the wizard's lists, which the screen shows and edits, and which says when any of them changes:
/// a row added or removed, or a value edited in one.
/// </summary>
/// <typeparam name="TRow">The row's view model.</typeparam>
internal sealed class TrackedRows<TRow>
    where TRow : class, INotifyPropertyChanged
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="TrackedRows{TRow}"/> class, with no rows.
    /// </summary>
    public TrackedRows()
    {
        this.Items = [];
    }

    #endregion Constructors

    #region Events

    /// <summary>
    /// Occurs when a row is added or removed, or a value in one changes.
    /// </summary>
    public event EventHandler? Changed;

    #endregion Events

    #region Properties

    /// <summary>
    /// Gets the rows, which the screen's list shows.
    /// </summary>
    public ObservableCollection<TRow> Items { get; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Adds a row at the end.
    /// </summary>
    /// <param name="row">The row.</param>
    public void Add(TRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        row.PropertyChanged += this.OnRowChanged;
        this.Items.Add(row);
        this.Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Removes a row.
    /// </summary>
    /// <param name="row">The row.</param>
    public void Remove(TRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!this.Items.Remove(row))
        {
            return;
        }

        row.PropertyChanged -= this.OnRowChanged;
        this.Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Removes every row.
    /// </summary>
    public void Clear()
    {
        foreach (TRow row in this.Items.ToArray())
        {
            row.PropertyChanged -= this.OnRowChanged;
        }

        this.Items.Clear();
        this.Changed?.Invoke(this, EventArgs.Empty);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Says that a value in a row changed.
    /// </summary>
    /// <param name="sender">The row.</param>
    /// <param name="e">Which value.</param>
    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        this.Changed?.Invoke(this, EventArgs.Empty);
    }

    #endregion Private Methods
}
