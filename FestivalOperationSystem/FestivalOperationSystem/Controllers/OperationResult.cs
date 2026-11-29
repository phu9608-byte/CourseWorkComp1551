namespace FestivalOperationSystem.Controllers
{
    /// <summary>
    /// What the Controller sends back to a form: whether the action worked and a message to show.
    /// Forms check <see cref="Success"/> instead of catching exceptions themselves.
    /// </summary>
    public class OperationResult
    {
        /// <summary>Use the Ok and Fail factory methods; they make the intent clear at the call site.</summary>
        protected OperationResult(bool success, string message)
        {
            // Getter-only properties: a result cannot be changed after it is created.
            Success = success;
            Message = message;
        }

        /// <summary>True when the action worked.</summary>
        public bool Success { get; }
        /// <summary>Text for the user: a confirmation on success, the reason on failure.</summary>
        public string Message { get; }

        /// <summary>A successful result with an optional message.</summary>
        public static OperationResult Ok(string message = "")
        {
            return new OperationResult(true, message);
        }

        /// <summary>A failed result; the message explains what went wrong.</summary>
        public static OperationResult Fail(string message)
        {
            return new OperationResult(false, message);
        }
    }

    /// <summary>
    /// An <see cref="OperationResult"/> that also carries a value, e.g. the list of people or a new ID.
    /// <see cref="Value"/> is only meaningful when <see cref="OperationResult.Success"/> is true.
    /// </summary>
    public class OperationResult<T> : OperationResult
    {
        /// <summary>Private: results are created only through Ok and Fail.</summary>
        private OperationResult(bool success, string message, T value)
            : base(success, message)
        {
            // On failure the value is default(T) and the form must not use it.
            Value = value;
        }

        /// <summary>The data returned by the action, for example a list of people.</summary>
        public T Value { get; }

        /// <summary>A successful result carrying a value.</summary>
        public static OperationResult<T> Ok(T value, string message = "")
        {
            return new OperationResult<T>(true, message, value);
        }

        /// <summary>A failed result; Value is left at its default and must not be used.</summary>
        public static new OperationResult<T> Fail(string message)
        {
            return new OperationResult<T>(false, message, default!);
        }
    }
}
