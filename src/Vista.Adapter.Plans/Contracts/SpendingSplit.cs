namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// How a budget divides pay after tax between needs, wants and savings, to compare with the 50-30-20 guide: half for
/// needs, 30 percent for wants and 20 percent for savings. Each part's share is of <see cref="AfterTaxPay"/>.
/// </summary>
public sealed record SpendingSplit
{
    /// <summary>
    /// Gets gross pay less every tax deduction. Savings and benefit deductions are part of it, since the guide counts
    /// what they pay for.
    /// </summary>
    required public BudgetAmount AfterTaxPay { get; init; }

    /// <summary>
    /// Gets the needs: housing, every expense marked as a need, and every benefit deduction, such as a health
    /// insurance premium.
    /// </summary>
    required public SummaryLine Needs { get; init; }

    /// <summary>
    /// Gets the wants: every expense marked as a want.
    /// </summary>
    required public SummaryLine Wants { get; init; }

    /// <summary>
    /// Gets the savings: every savings deduction, and whatever the budget leaves over, since it is not spent. It is
    /// less than zero when the needs and wants take more than pay after tax, and its share is then
    /// <see langword="null"/>.
    /// </summary>
    required public SummaryLine Savings { get; init; }
}
