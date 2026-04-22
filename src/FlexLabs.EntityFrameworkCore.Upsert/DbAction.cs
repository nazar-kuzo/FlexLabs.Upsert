namespace FlexLabs.EntityFrameworkCore.Upsert;

/// <summary>
/// Specifies the type of database action to perform.
/// </summary>
public enum DbAction
{
    /// <summary>
    /// None
    /// </summary>
    None,

    /// <summary>
    /// Insert
    /// </summary>
    Insert,

    /// <summary>
    /// Update
    /// </summary>
    Update,
}
