namespace Vista.Adapter.Plans.Contracts;

/// <summary>
/// Whether the household rents its home or owns it.
/// </summary>
public enum HousingKind
{
    /// <summary>
    /// The household rents.
    /// </summary>
    Rent,

    /// <summary>
    /// The household owns its home. Planning for owners arrives in a later phase; the wizard offers it but cannot
    /// finish a budget with it yet.
    /// </summary>
    Own,
}
