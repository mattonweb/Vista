namespace Vista.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using System.Linq;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Works out what a budget adds up to. Every figure is carried as an exact year's worth and rounded to the cent only
/// when it is reported, so a total is never the sum of rounded parts.
/// </summary>
internal sealed class BudgetCalculator : IBudgetCalculator
{
    /// <summary>
    /// The number of months in a year.
    /// </summary>
    private const decimal MonthsPerYear = 12m;

    #region Public Methods

    /// <inheritdoc/>
    public BudgetSummary Summarize(Budget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        Income income = budget.Income;
        decimal grossPay = income.Paychecks.Sum(paycheck => Yearly(paycheck.GrossPay, paycheck.Frequency));
        decimal deducted = income.Deductions.Sum(deduction => Share(grossPay, deduction.Rate));
        decimal takeHomePay = grossPay - deducted;
        BudgetLine housing = budget.Housing.Payment;
        decimal housingCost = Yearly(housing);
        decimal fixedTotal = housingCost + budget.FixedExpenses.Sum(Yearly);
        decimal variableTotal = budget.VariableExpenses.Sum(Yearly);
        decimal expenseTotal = fixedTotal + variableTotal;
        return new BudgetSummary
        {
            GrossPay = Amount(grossPay),
            Deductions = [.. income.Deductions.Select(deduction => Line(deduction, grossPay))],
            TakeHomePay = Amount(takeHomePay),
            Housing = Line(housing),
            FixedExpenses = Lines(budget.FixedExpenses),
            FixedTotal = Amount(fixedTotal),
            VariableExpenses = Lines(budget.VariableExpenses),
            VariableTotal = Amount(variableTotal),
            ExpenseTotal = Amount(expenseTotal),
            Difference = Amount(takeHomePay - expenseTotal),
            HousingShareOfGrossPay = ShareOf(housingCost, grossPay),
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets how many times a year a payment at a frequency is made.
    /// </summary>
    /// <param name="frequency">The frequency.</param>
    /// <returns>The number of payments a year.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The frequency is not one Vista knows.</exception>
    private static decimal PaymentsPerYear(PaymentFrequency frequency)
    {
        return frequency switch
        {
            PaymentFrequency.Weekly =>
                52m,
            PaymentFrequency.EveryTwoWeeks =>
                26m,
            PaymentFrequency.TwiceAMonth =>
                24m,
            PaymentFrequency.Monthly =>
                12m,
            PaymentFrequency.Quarterly =>
                4m,
            PaymentFrequency.TwiceAYear =>
                2m,
            PaymentFrequency.Yearly =>
                1m,
            _ =>
                throw new ArgumentOutOfRangeException(nameof(frequency), frequency, "The frequency is not known."),
        };
    }

    /// <summary>
    /// Gets a year's worth of a payment made at a frequency.
    /// </summary>
    /// <param name="payment">One payment.</param>
    /// <param name="frequency">How often it is made.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Yearly(Money payment, PaymentFrequency frequency)
    {
        return payment.Dollars * PaymentsPerYear(frequency);
    }

    /// <summary>
    /// Gets a year's worth of a budget line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Yearly(BudgetLine line)
    {
        return Yearly(line.Amount, line.Frequency);
    }

    /// <summary>
    /// Gets a percentage of an amount.
    /// </summary>
    /// <param name="amount">The amount, in dollars.</param>
    /// <param name="rate">The percentage.</param>
    /// <returns>The share, in dollars, unrounded.</returns>
    private static decimal Share(decimal amount, Percentage rate)
    {
        return amount * rate.Percent / 100m;
    }

    /// <summary>
    /// Gets one amount as a share of another, to a tenth of a percent.
    /// </summary>
    /// <param name="part">The amount compared.</param>
    /// <param name="whole">The amount it is compared with.</param>
    /// <returns>The share; <see langword="null"/> when the whole is not more than zero.</returns>
    private static Percentage? ShareOf(decimal part, decimal whole)
    {
        if (whole <= 0m)
        {
            return null;
        }

        return new Percentage(Math.Round(part / whole * 100m, 1, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Gets a year's worth as a summary amount: the year's and a month's worth, each rounded to the cent.
    /// </summary>
    /// <param name="yearly">The year's worth, in dollars, unrounded.</param>
    /// <returns>The amount.</returns>
    private static BudgetAmount Amount(decimal yearly)
    {
        return new BudgetAmount
        {
            Monthly = Cents(yearly / MonthsPerYear),
            Yearly = Cents(yearly),
        };
    }

    /// <summary>
    /// Rounds dollars to the cent, a half cent away from zero, as a person would.
    /// </summary>
    /// <param name="dollars">The dollars.</param>
    /// <returns>The money.</returns>
    private static Money Cents(decimal dollars)
    {
        return new Money(Math.Round(dollars, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Gets a budget line as a summary line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(BudgetLine line)
    {
        return new SummaryLine { Name = line.Name, Amount = Amount(Yearly(line)) };
    }

    /// <summary>
    /// Gets a deduction as a summary line.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <param name="grossPay">The year's gross pay it is a share of, in dollars.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(Deduction deduction, decimal grossPay)
    {
        return new SummaryLine { Name = deduction.Name, Amount = Amount(Share(grossPay, deduction.Rate)) };
    }

    /// <summary>
    /// Gets budget lines as summary lines, in the same order.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The summary lines.</returns>
    private static ImmutableArray<SummaryLine> Lines(ImmutableArray<BudgetLine> lines)
    {
        return [.. lines.Select(Line)];
    }

    #endregion Private Methods
}
