namespace Vista.Application.Desktop.Views;

using Avalonia.Controls;

/// <summary>
/// A budget's summary, as the wizard's review and the budget page show it. It has no code of its own; its markup
/// binds to the summary's view model. Avalonia's XAML source generator requires the partial class.
/// </summary>
internal sealed partial class SummaryView : UserControl
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SummaryView"/> class.
    /// </summary>
    public SummaryView()
    {
        this.InitializeComponent();
    }

    #endregion Constructors
}
