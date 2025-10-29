namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Result of an Operation.
    /// Stores a payload within <see cref="Data"/> and an Optional <see cref="Message"/>
    /// </summary>
    /// <typeparam name="T">The Type of the Payload stored within <see cref="Data"/>. Must be a reference type (<c>where T : class</c>)</typeparam>
    public class Result<T> where T : class
    {
        /// <summary>
        /// Optional message that described the result (eg. note or status)
        /// Can be <see langword="null"/> or whitespace
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// The payload associated with the result
        /// </summary>
        public T Data { get; }

        /// <summary>
        /// True if <see cref="Message"/> is not empty, <see langword="null"/> or whitespace
        /// </summary>
        public bool HasMessage => !string.IsNullOrWhiteSpace(Message);

        /// <summary>
        /// Initializes a new Instance of the <see cref="Result{T}"/> class, a data payload must be provided with an optional message 
        /// </summary>
        /// <param name="data">The data payload for the Result</param>
        /// <param name="message">The optional message explaining the result</param>
        public Result(T data, string? message = null)
        {
            Data = data;

            if (message is not null)
                Message = message;
        }
    }
}
