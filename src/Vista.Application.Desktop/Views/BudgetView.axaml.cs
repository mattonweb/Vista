namespace Vista.Application.Desktop.Views;

using Avalonia.Controls;

/// <summary>
/// The open plan's page. It has no code of its own; its markup binds to the plan's view model. Avalonia's XAML source
/// generator requires the partial class.
/// </summary>
internal sealed partial class BudgetView : UserControl
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetView"/> class.
    /// </summary>
    public BudgetView()
    {
        this.InitializeComponent();
    }

    #endregion Constructors
}
