
namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Result of an Operation.
    /// Stores a status within <see cref="Result.Status"/>, payload within <see cref="Data"/> and an Optional <see cref="Result.Message"/>
    /// </summary>
    /// <typeparam name="T">The Type of the Payload stored within <see cref="Data"/></typeparam>
    public class Result<T> : Result
    {
        /// <summary>
        /// The payload associated with the Result
        /// </summary>
        public T? Data { get; }

        /// <summary>
        /// True if <see cref="Data"/> is not <see langword="null"/>
        /// </summary>
        public bool HasData => Data is not null;

        /// <summary>
        /// Initializes a new Instance of the <see cref="Result{T}"/> class, a data payload must be provided with an optional message and stack trace
        /// </summary>
        /// <param name="status">The status of the Result</param>
        /// <param name="data">The data payload for the Result</param>
        /// <param name="message">The optional message explaining the Result</param>
        /// <param name="stackTrace">The optional stack trace or diagnostic output describing an error</param>
        public Result(ResultStatus status, T? data = default, string? message = null, string? stackTrace = null) : base(status, message, stackTrace)
        {
            if (data is not null)
                Data = data;
        }
    }
}
