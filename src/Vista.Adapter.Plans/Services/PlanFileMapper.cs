namespace Vista.Adapter.Plans.Services;

using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Entities;

/// <summary>
/// Maps a plan to the plan file's JSON shape and back. This is the one place the file's shape is known outside the
/// entities themselves.
/// </summary>
internal static class PlanFileMapper
{
    /// <summary>
    /// How a month is written in the file: the budget's starting month, and a line's first and last.
    /// </summary>
    private const string MonthFormat = "yyyy-MM";

    #region Public Methods

    /// <summary>
    /// Gets a plan in the file's shape.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The file's contents.</returns>
    public static PlanFile ToFile(Plan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        Budget budget = plan.Budget;
        Income income = budget.Income;
        return new PlanFile
        {
            Format = PlanFile.CurrentFormat,
            Household = [.. plan.Household.People.Select(ToEntry)],
            Budget = new BudgetEntry
            {
                Starts = Written(budget.Starts),
                Paychecks = [.. income.Paychecks.Select(ToEntry)],
                Deductions = [.. income.Deductions.Select(ToEntry)],
                FixedDeductions = [.. income.FixedDeductions.Select(ToEntry)],
                Housing = new HousingEntry
                {
                    Kind = budget.Housing.Kind,
                    Payment = ToEntry(budget.Housing.Payment, null),
                },
                FixedExpenses = [.. budget.FixedExpenses.Select(line => ToEntry(line, line.Necessity))],
                VariableExpenses = [.. budget.VariableExpenses.Select(line => ToEntry(line, line.Necessity))],
            },
        };
    }

    /// <summary>
    /// Gets the plan a file holds.
    /// </summary>
    /// <param name="file">The file's contents.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="ArgumentException">A value in the file is missing or not one a plan can hold.</exception>
    /// <exception cref="FormatException">A month is not written as <c>yyyy-MM</c>.</exception>
    public static Plan ToPlan(PlanFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        BudgetEntry budget = file.Budget;
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(budget.Housing);
        return new Plan
        {
            Household = new Household { People = Present(file.Household).Select(ToPerson).ToImmutableArray() },
            Budget = new Budget
            {
                Starts = ReadMonth(budget.Starts),
                Income = new Income
                {
                    Paychecks = Present(budget.Paychecks).Select(ToPaycheck).ToImmutableArray(),
                    Deductions = Present(budget.Deductions).Select(ToDeduction).ToImmutableArray(),
                    FixedDeductions = Optional(budget.FixedDeductions).Select(ToFixedDeduction).ToImmutableArray(),
                },
                Housing = new Housing
                {
                    Kind = budget.Housing.Kind,
                    Payment = ToLine(budget.Housing.Payment, Necessity.Need),
                },
                FixedExpenses = Present(budget.FixedExpenses)
                    .Select(entry => ToLine(entry, Necessity.Need))
                    .ToImmutableArray(),
                VariableExpenses = Present(budget.VariableExpenses)
                    .Select(entry => ToLine(entry, Necessity.Want))
                    .ToImmutableArray(),
            },
        };
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets a list the file must hold, refusing one it left out.
    /// </summary>
    /// <typeparam name="T">The list's entry type.</typeparam>
    /// <param name="entries">The list, as the file holds it.</param>
    /// <returns>The same list.</returns>
    /// <exception cref="ArgumentException">The file left the list out.</exception>
    private static ImmutableArray<T> Present<T>(ImmutableArray<T> entries)
    {
        if (entries.IsDefault)
        {
            throw new ArgumentException("The plan file leaves out a list it must hold.", nameof(entries));
        }

        return entries;
    }

    /// <summary>
    /// Gets a list a later version of the format added, reading one the file left out as empty: the file was written
    /// before the list existed.
    /// </summary>
    /// <typeparam name="T">The list's entry type.</typeparam>
    /// <param name="entries">The list, as the file holds it.</param>
    /// <returns>The same list, or an empty one.</returns>
    private static ImmutableArray<T> Optional<T>(ImmutableArray<T> entries)
    {
        return entries.IsDefault ? [] : entries;
    }

    /// <summary>
    /// Gets a household member in the file's shape.
    /// </summary>
    /// <param name="person">The member.</param>
    /// <returns>The entry.</returns>
    private static PersonEntry ToEntry(Person person)
    {
        return new PersonEntry { Name = person.Name.Value, BirthDate = person.BirthDate, Role = person.Role };
    }

    /// <summary>
    /// Gets a paycheck in the file's shape.
    /// </summary>
    /// <param name="paycheck">The paycheck.</param>
    /// <returns>The entry.</returns>
    private static PaycheckEntry ToEntry(Paycheck paycheck)
    {
        return new PaycheckEntry
        {
            Earner = paycheck.Earner.Value,
            GrossPay = paycheck.GrossPay.Dollars,
            Frequency = paycheck.Frequency,
        };
    }

    /// <summary>
    /// Gets a deduction in the file's shape.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <returns>The entry.</returns>
    private static DeductionEntry ToEntry(Deduction deduction)
    {
        return new DeductionEntry
        {
            Name = deduction.Name.Value,
            Kind = deduction.Kind,
            Rate = deduction.Rate.Percent,
            Earner = deduction.Earner is PersonName earner ? earner.Value : null,
        };
    }

    /// <summary>
    /// Gets a fixed deduction in the file's shape.
    /// </summary>
    /// <param name="deduction">The deduction.</param>
    /// <returns>The entry.</returns>
    private static FixedDeductionEntry ToEntry(FixedDeduction deduction)
    {
        return new FixedDeductionEntry
        {
            Name = deduction.Name.Value,
            Kind = deduction.Kind,
            Amount = deduction.Amount.Dollars,
            Frequency = deduction.Frequency,
        };
    }

    /// <summary>
    /// Gets a budget line in the file's shape.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="necessity">
    /// Whether it is a need or a want; <see langword="null"/> to leave it out, as for housing.
    /// </param>
    /// <returns>The entry.</returns>
    private static LineEntry ToEntry(BudgetLine line, Necessity? necessity)
    {
        return new LineEntry
        {
            Name = line.Name.Value,
            Amount = line.Amount.Dollars,
            Frequency = line.Frequency,
            DueMonth = line.DueMonth is MonthOfYear due ? due.Month : null,
            FirstMonth = line.FirstMonth is BudgetMonth first ? Written(first) : null,
            LastMonth = line.LastMonth is BudgetMonth last ? Written(last) : null,
            Necessity = necessity,
        };
    }

    /// <summary>
    /// Gets the household member a file entry holds.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The member.</returns>
    private static Person ToPerson(PersonEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new Person
        {
            Name = new PersonName(entry.Name),
            BirthDate = entry.BirthDate,
            Role = Known(entry.Role),
        };
    }

    /// <summary>
    /// Gets the paycheck a file entry holds.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The paycheck.</returns>
    private static Paycheck ToPaycheck(PaycheckEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new Paycheck
        {
            Earner = new PersonName(entry.Earner),
            GrossPay = new Money(entry.GrossPay),
            Frequency = Known(entry.Frequency),
        };
    }

    /// <summary>
    /// Gets the deduction a file entry holds.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The deduction.</returns>
    private static Deduction ToDeduction(DeductionEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new Deduction
        {
            Name = new LineName(entry.Name),
            Kind = Known(entry.Kind),
            Rate = new Percentage(entry.Rate),
            Earner = entry.Earner is string earner ? new PersonName(earner) : null,
        };
    }

    /// <summary>
    /// Gets the fixed deduction a file entry holds.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The deduction.</returns>
    private static FixedDeduction ToFixedDeduction(FixedDeductionEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new FixedDeduction
        {
            Name = new LineName(entry.Name),
            Kind = Known(entry.Kind),
            Amount = new Money(entry.Amount),
            Frequency = Known(entry.Frequency),
        };
    }

    /// <summary>
    /// Gets the budget line a file entry holds.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <param name="usual">
    /// Whether the line is a need or a want when the entry does not say, as one written before format 1 held it.
    /// </param>
    /// <returns>The line.</returns>
    private static BudgetLine ToLine(LineEntry entry, Necessity usual)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new BudgetLine
        {
            Name = new LineName(entry.Name),
            Amount = new Money(entry.Amount),
            Frequency = Known(entry.Frequency),
            DueMonth = entry.DueMonth is int due ? new MonthOfYear(due) : null,
            FirstMonth = entry.FirstMonth is string first ? ReadMonth(first) : null,
            LastMonth = entry.LastMonth is string last ? ReadMonth(last) : null,
            Necessity = Known(entry.Necessity ?? usual),
        };
    }

    /// <summary>
    /// Gets a month as the file writes it.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <returns>The text, such as 2027-03.</returns>
    private static string Written(BudgetMonth month)
    {
        return new DateOnly(month.Year, month.Month, 1).ToString(MonthFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Gets the month the file writes as text.
    /// </summary>
    /// <param name="text">The text, such as 2027-03.</param>
    /// <returns>The month.</returns>
    /// <exception cref="ArgumentNullException">The file left the month out.</exception>
    /// <exception cref="FormatException">The month is not written as <c>yyyy-MM</c>.</exception>
    private static BudgetMonth ReadMonth(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        DateOnly month = DateOnly.ParseExact(text, MonthFormat, CultureInfo.InvariantCulture);
        return new BudgetMonth(month.Year, month.Month);
    }

    /// <summary>
    /// Refuses an enum value the file holds as a number Vista does not define.
    /// </summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not defined.</exception>
    private static TEnum Known<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "The plan file holds a value Vista does not know.");
        }

        return value;
    }

    #endregion Private Methods
}
