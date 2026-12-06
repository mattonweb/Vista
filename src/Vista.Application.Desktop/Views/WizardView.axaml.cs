namespace Vista.Application.Desktop.Views;

using Avalonia.Controls;

/// <summary>
/// The onboarding wizard's page. It has no code of its own; its markup binds to the wizard's view model. Avalonia's
/// XAML source generator requires the partial class.
/// </summary>
internal sealed partial class WizardView : UserControl
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="WizardView"/> class.
    /// </summary>
    public WizardView()
    {
        this.InitializeComponent();
    }

    #endregion Constructors
}
