namespace FestivalOperationSystem.Services
{
    /// <summary>
    /// Thrown when a request breaks a business rule, for example a duplicate email
    /// or the wrong number of genres. The message is written to be shown to the user.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        // Thrown by PersonService; PersonController catches it and shows the message to the user.
        public BusinessRuleException(string message)
            : base(message)
        {
        }
    }
}
