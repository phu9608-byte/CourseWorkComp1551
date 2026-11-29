namespace FestivalOperationSystem.Models
{
    /// <summary>
    /// Contract type of a crew member.
    /// The names match the values stored in the Crew.EmploymentType column.
    /// </summary>
    public enum EmploymentType
    {
        // The names match the values allowed by the CK_Crew_EmploymentType constraint in the database.
        FullTime,
        PartTime
    }
}
