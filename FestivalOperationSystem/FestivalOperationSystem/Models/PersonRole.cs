namespace FestivalOperationSystem.Models
{
    /// <summary>
    /// The three groups of people the festival manages.
    /// The names match the values stored in the People.Role column.
    /// </summary>
    public enum PersonRole
    {
        // The names match the values allowed by the CK_People_Role constraint in the database.
        Performer,
        Crew,
        Vendor
    }
}
