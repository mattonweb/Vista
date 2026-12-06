namespace Vista.Application.Desktop.Views;

using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Vista.Application.Desktop.ViewModels;

/// <summary>
/// The open plan's page. Its markup binds to the plan's view model; its one piece of code scrolls the details to the
/// group whose card opened them, which only the view can do. Avalonia's XAML source generator requires the partial
/// class.
/// </summary>
internal sealed partial class BudgetView : UserControl
{
    /// <summary>
    /// The space left above a group's card when the details open at it.
    /// </summary>
    private const double SpaceAbove = 8d;

    private BudgetViewModel? _budget;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetView"/> class.
    /// </summary>
    public BudgetView()
    {
        this.InitializeComponent();
        this.DataContextChanged += this.OnDataContextChanged;
    }

    #endregion Constructors

    #region Private Methods

    /// <summary>
    /// Gets the name of the details card that shows a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <returns>The card's name.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The group is not one Vista knows.</exception>
    private static string CardName(BudgetGroup group)
    {
        return group switch
        {
            BudgetGroup.Income =>
                "IncomeCard",
            BudgetGroup.Fixed =>
                "FixedCard",
            BudgetGroup.Variable =>
                "VariableCard",
            _ =>
                throw new ArgumentOutOfRangeException(nameof(group), group, "The group is not known."),
        };
    }

    /// <summary>
    /// Follows the plan the page shows.
    /// </summary>
    /// <param name="sender">The page.</param>
    /// <param name="e">Nothing.</param>
    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (this._budget is not null)
        {
            this._budget.PropertyChanged -= this.OnBudgetChanged;
        }

        this._budget = this.DataContext as BudgetViewModel;
        if (this._budget is not null)
        {
            this._budget.PropertyChanged += this.OnBudgetChanged;
        }
    }

    /// <summary>
    /// Scrolls the details to the group whose card opened them, once they are laid out.
    /// </summary>
    /// <param name="sender">The plan.</param>
    /// <param name="e">Which property changed.</param>
    private void OnBudgetChanged(object? sender, PropertyChangedEventArgs e)
    {
        BudgetViewModel? budget = this._budget;
        if (e.PropertyName != nameof(BudgetViewModel.IsDetailsShown) || budget is not { IsDetailsShown: true })
        {
            return;
        }

        string cardName = CardName(budget.DetailsGroup);
        Dispatcher.UIThread.Post(() => this.ScrollToCard(cardName), DispatcherPriority.Loaded);
    }

    /// <summary>
    /// Scrolls the details so that a card is at the top, or to the very top for the first card.
    /// </summary>
    /// <param name="cardName">The card's name.</param>
    private void ScrollToCard(string cardName)
    {
        Border? card = this.Details.FindControl<Border>(cardName);
        Point? top = card?.TranslatePoint(default, this.DetailsContent);
        double offset = cardName == CardName(BudgetGroup.Income) || top is null ? 0d : top.Value.Y - SpaceAbove;
        this.DetailsScroller.Offset = new Vector(0d, Math.Max(0d, offset));
    }

    #endregion Private Methods
}
