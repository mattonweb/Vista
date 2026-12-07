namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// Whether an expense is one the household needs or one it wants, as the 50-30-20 guide divides spending.
/// </summary>
public enum Necessity
{
    /// <summary>
    /// An expense the household needs: housing, utilities, insurance, groceries, loan payments.
    /// </summary>
    Need,

    /// <summary>
    /// An expense that makes life nicer but could be done without: dining out, entertainment, a gym.
    /// </summary>
    Want,
}
