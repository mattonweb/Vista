namespace Vista.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using System.Linq;
using Vista.Adapter.Plans.Contracts;

/// <summary>
/// Works out what a budget adds up to. Every figure is carried as an exact year's worth and rounded to the cent only
/// when it is reported, so a total is never the sum of rounded parts. An expense's year's worth is what it costs in
/// the budget's first twelve months, so one that starts or ends within them counts only for the months it is paid.
/// </summary>
internal sealed class BudgetCalculator : IBudgetCalculator
{
    /// <summary>
    /// The number of months in a year.
    /// </summary>
    private const decimal MonthsPerYear = 12m;

    /// <summary>
    /// The number of months the month-by-month view covers: the budget's first year.
    /// </summary>
    private const int MonthsShown = 12;

    #region Public Methods

    /// <inheritdoc/>
    public BudgetSummary Summarize(Budget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        Income income = budget.Income;
        decimal grossPay = income.Paychecks.Sum(paycheck => Yearly(paycheck.GrossPay, paycheck.Frequency));
        decimal deducted = income.Deductions.Sum(deduction => Taken(deduction, income))
            + income.FixedDeductions.Sum(deduction => Yearly(deduction.Amount, deduction.Frequency));
        decimal takeHomePay = grossPay - deducted;
        decimal savedFromPay = DeductedAs(income, DeductionKind.Savings);
        BudgetLine housing = budget.Housing.Payment;
        ImmutableArray<BudgetMonth> firstYear = [.. Enumerable.Range(0, MonthsShown).Select(budget.Starts.AddMonths)];
        decimal housingCost = Yearly(housing, firstYear);
        decimal fixedTotal = housingCost + budget.FixedExpenses.Sum(line => Yearly(line, firstYear));
        decimal variableTotal = budget.VariableExpenses.Sum(line => Yearly(line, firstYear));
        decimal expenseTotal = fixedTotal + variableTotal;
        ImmutableArray<BudgetLine> expenses = [housing, .. budget.FixedExpenses, .. budget.VariableExpenses];
        ImmutableArray<MonthSummary> months = [.. firstYear.Select(month => Month(month, takeHomePay, expenses))];
        return new BudgetSummary
        {
            GrossPay = Amount(grossPay),
            Paychecks = [.. income.Paychecks.Select(paycheck => Line(paycheck, grossPay))],
            Deductions =
            [
                .. income.Deductions.Select(deduction => Line(deduction, income, grossPay)),
                .. income.FixedDeductions.Select(deduction => Line(deduction, grossPay)),
            ],
            TakeHomePay = Amount(takeHomePay),
            TakeHomeShareOfGrossPay = ShareOf(takeHomePay, grossPay),
            SavedFromPay = Amount(savedFromPay),
            Housing = Line(housing, firstYear, expenseTotal),
            FixedExpenses = Lines(budget.FixedExpenses, firstYear, expenseTotal),
            FixedTotal = Amount(fixedTotal),
            FixedShareOfExpenses = ShareOf(fixedTotal, expenseTotal),
            VariableExpenses = Lines(budget.VariableExpenses, firstYear, expenseTotal),
            VariableTotal = Amount(variableTotal),
            VariableShareOfExpenses = ShareOf(variableTotal, expenseTotal),
            ExpenseTotal = Amount(expenseTotal),
            Difference = Amount(takeHomePay - expenseTotal),
            Split = Split(budget, firstYear, grossPay),
            HousingShareOfGrossPay = ShareOf(housingCost, grossPay),
            Months = months,
            TightestMonth = months.OrderBy(month => month.Difference.Dollars).First(),
            MonthsDiffer = months.Select(month => month.Expenses).Distinct().Skip(1).Any(),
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
    /// Gets a full year's worth of a budget line, as though it were paid every month of the year.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Yearly(BudgetLine line)
    {
        return Yearly(line.Amount, line.Frequency);
    }

    /// <summary>
    /// Gets what a budget line costs in the budget's first twelve months: its full year's worth when it is paid in
    /// all of them, otherwise only what falls in the months it is paid.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="firstYear">The budget's first twelve months.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Yearly(BudgetLine line, ImmutableArray<BudgetMonth> firstYear)
    {
        return firstYear.All(month => IsPaidIn(line, month))
            ? Yearly(line)
            : firstYear.Sum(month => CostIn(line, month));
    }

    /// <summary>
    /// Gets whether a line is paid in a month: the month is not before its first month nor after its last.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="month">The month.</param>
    /// <returns><see langword="true"/> when the line is paid in the month.</returns>
    private static bool IsPaidIn(BudgetLine line, BudgetMonth month)
    {
        bool started = line.FirstMonth is not BudgetMonth first || first <= month;
        bool ended = line.LastMonth is BudgetMonth last && last < month;
        return started && !ended;
    }

    /// <summary>
    /// Gets whether a line comes due in particular months: it has a due month and is paid less often than monthly.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns><see langword="true"/> when the line falls only in its due months.</returns>
    private static bool HasDueMonth(BudgetLine line)
    {
        return line.DueMonth is not null && PaymentsPerYear(line.Frequency) < MonthsPerYear;
    }

    /// <summary>
    /// Gets what a line costs in one calendar month: nothing in a month it is not paid; a whole payment in a month it
    /// comes due and nothing in the others, when it has a due month; otherwise a twelfth of its full year's worth.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="month">The calendar month.</param>
    /// <returns>The month's cost, in dollars, unrounded.</returns>
    private static decimal CostIn(BudgetLine line, BudgetMonth month)
    {
        if (!IsPaidIn(line, month))
        {
            return 0m;
        }

        if (line.DueMonth is not MonthOfYear due || !HasDueMonth(line))
        {
            return Yearly(line) / MonthsPerYear;
        }

        // Every three, six or twelve months from the due month, whichever year it is in.
        int monthsBetween = (int)(MonthsPerYear / PaymentsPerYear(line.Frequency));
        bool isDue = (month.Month - due.Month + 12) % monthsBetween == 0;
        return isDue ? line.Amount.Dollars : 0m;
    }

    /// <summary>
    /// Gets what one month of the budget adds up to.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <param name="takeHomePay">The year's take-home pay, in dollars, unrounded.</param>
    /// <param name="expenses">Every expense, housing included.</param>
    /// <returns>The month's summary.</returns>
    private static MonthSummary Month(BudgetMonth month, decimal takeHomePay, ImmutableArray<BudgetLine> expenses)
    {
        decimal monthlyTakeHomePay = takeHomePay / MonthsPerYear;
        decimal monthlyExpenses = expenses.Sum(line => CostIn(line, month));
        return new MonthSummary
        {
            Month = month,
            TakeHomePay = Cents(monthlyTakeHomePay),
            Expenses = Cents(monthlyExpenses),
            Difference = Cents(monthlyTakeHomePay - monthlyExpenses),
        };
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
    /// Gets a year's worth of a deduction: its rate of the gross pay of the paychecks it is taken from.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <param name="income">The paychecks.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Taken(Deduction deduction, Income income)
    {
        PersonName? earner = deduction.Earner;
        decimal grossPay = income.Paychecks
            .Where(paycheck => earner is null || paycheck.Earner == earner)
            .Sum(paycheck => Yearly(paycheck.GrossPay, paycheck.Frequency));
        return Share(grossPay, deduction.Rate);
    }

    /// <summary>
    /// Gets a year's worth of every deduction of one kind, whether a share of pay or a set amount.
    /// </summary>
    /// <param name="income">The paychecks and their deductions.</param>
    /// <param name="kind">The kind.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal DeductedAs(Income income, DeductionKind kind)
    {
        decimal shares = income.Deductions
            .Where(deduction => deduction.Kind == kind)
            .Sum(deduction => Taken(deduction, income));
        decimal setAmounts = income.FixedDeductions
            .Where(deduction => deduction.Kind == kind)
            .Sum(deduction => Yearly(deduction.Amount, deduction.Frequency));
        return shares + setAmounts;
    }

    /// <summary>
    /// Gets a year's worth of every expense apart from housing that is marked as a need, or as a want.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="firstYear">The budget's first twelve months.</param>
    /// <param name="necessity">Need or want.</param>
    /// <returns>The year's worth, in dollars, unrounded.</returns>
    private static decimal Marked(Budget budget, ImmutableArray<BudgetMonth> firstYear, Necessity necessity)
    {
        return budget.FixedExpenses
            .Concat(budget.VariableExpenses)
            .Where(line => line.Necessity == necessity)
            .Sum(line => Yearly(line, firstYear));
    }

    /// <summary>
    /// Gets how pay after tax divides between needs, wants and savings. Savings are what is left of pay after tax
    /// once the needs and wants are paid: the savings deductions and whatever the budget leaves over.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="firstYear">The budget's first twelve months.</param>
    /// <param name="grossPay">The year's gross pay of every paycheck, in dollars.</param>
    /// <returns>The split.</returns>
    private static SpendingSplit Split(Budget budget, ImmutableArray<BudgetMonth> firstYear, decimal grossPay)
    {
        Income income = budget.Income;
        decimal afterTaxPay = grossPay - DeductedAs(income, DeductionKind.Tax);
        decimal needs = Yearly(budget.Housing.Payment, firstYear)
            + DeductedAs(income, DeductionKind.Benefit)
            + Marked(budget, firstYear, Necessity.Need);
        decimal wants = Marked(budget, firstYear, Necessity.Want);
        return new SpendingSplit
        {
            AfterTaxPay = Amount(afterTaxPay),
            Needs = Line(new LineName("Needs"), needs, afterTaxPay),
            Wants = Line(new LineName("Wants"), wants, afterTaxPay),
            Savings = Line(new LineName("Savings"), afterTaxPay - needs - wants, afterTaxPay),
        };
    }

    /// <summary>
    /// Gets one amount as a share of another, to a tenth of a percent.
    /// </summary>
    /// <param name="part">The amount compared.</param>
    /// <param name="whole">The amount it is compared with.</param>
    /// <returns>
    /// The share; <see langword="null"/> when the whole is not more than zero, or the part is less than zero, since a
    /// share is never negative.
    /// </returns>
    private static Percentage? ShareOf(decimal part, decimal whole)
    {
        if (whole <= 0m || part < 0m)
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
    /// Gets a summary line for a year's worth, with its share of what its section is measured against.
    /// </summary>
    /// <param name="name">The line's name.</param>
    /// <param name="yearly">The line's year's worth, in dollars, unrounded.</param>
    /// <param name="whole">The year's worth it is a share of, in dollars, unrounded.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(LineName name, decimal yearly, decimal whole)
    {
        return new SummaryLine { Name = name, Amount = Amount(yearly), Share = ShareOf(yearly, whole) };
    }

    /// <summary>
    /// Gets a paycheck as a summary line, named for its earner.
    /// </summary>
    /// <param name="paycheck">The paycheck.</param>
    /// <param name="grossPay">The year's gross pay of every paycheck, in dollars.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(Paycheck paycheck, decimal grossPay)
    {
        LineName name = new LineName(paycheck.Earner.Value + "'s pay");
        return Line(name, Yearly(paycheck.GrossPay, paycheck.Frequency), grossPay);
    }

    /// <summary>
    /// Gets an expense as a summary line, with the months it starts and ends.
    /// </summary>
    /// <param name="line">The expense.</param>
    /// <param name="firstYear">The budget's first twelve months.</param>
    /// <param name="expenseTotal">The year's worth of every expense, in dollars.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(BudgetLine line, ImmutableArray<BudgetMonth> firstYear, decimal expenseTotal)
    {
        BudgetMonth? first = line.FirstMonth is BudgetMonth month && month > firstYear[0] ? month : null;
        return Line(line.Name, Yearly(line, firstYear), expenseTotal) with
        {
            FirstMonth = first,
            LastMonth = line.LastMonth,
        };
    }

    /// <summary>
    /// Gets a deduction as a summary line.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <param name="income">The paychecks it is taken from.</param>
    /// <param name="grossPay">The year's gross pay of every paycheck, which its share is of, in dollars.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(Deduction deduction, Income income, decimal grossPay)
    {
        return Line(deduction.Name, Taken(deduction, income), grossPay);
    }

    /// <summary>
    /// Gets a fixed deduction as a summary line.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <param name="grossPay">The year's gross pay it comes out of, in dollars.</param>
    /// <returns>The summary line.</returns>
    private static SummaryLine Line(FixedDeduction deduction, decimal grossPay)
    {
        return Line(deduction.Name, Yearly(deduction.Amount, deduction.Frequency), grossPay);
    }

    /// <summary>
    /// Gets expenses as summary lines, in the same order.
    /// </summary>
    /// <param name="lines">The expenses.</param>
    /// <param name="firstYear">The budget's first twelve months.</param>
    /// <param name="expenseTotal">The year's worth of every expense, in dollars.</param>
    /// <returns>The summary lines.</returns>
    private static ImmutableArray<SummaryLine> Lines(
        ImmutableArray<BudgetLine> lines,
        ImmutableArray<BudgetMonth> firstYear,
        decimal expenseTotal)
    {
        return [.. lines.Select(line => Line(line, firstYear, expenseTotal))];
    }

    #endregion Private Methods
}
