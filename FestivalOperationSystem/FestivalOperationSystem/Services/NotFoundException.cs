namespace FestivalOperationSystem.Services
{
    /// <summary>
    /// Thrown when no record matches the requested PersonID
    /// (or the record exists but is in the wrong state, e.g. already deleted).
    /// </summary>
    public class NotFoundException : Exception
    {
        // Used for an unknown or soft-deleted PersonID, so the user sees "Record not found" instead of a crash.
        public NotFoundException(string message)
            : base(message)
        {
        }
    }
}
