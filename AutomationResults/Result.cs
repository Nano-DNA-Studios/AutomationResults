namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Result of an Operation.
    /// Stores a status within <see cref="Status"/> and an Optional <see cref="Message"/>
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Optional message that described the result (eg. note or status)
        /// Can be <see langword="null"/> or whitespace
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Optional stack trace or diagnostic output describing an error or failure
        /// Can be <see langword="null"/> or whitespacel 
        /// </summary>
        public string? StackTrace { get; }

        /// <summary>
        /// The status of the Result, can be Success, Warning or Error
        /// </summary>
        public ResultStatus Status { get; }

        /// <summary>
        /// True if <see cref="Message"/> is not empty, <see langword="null"/> or whitespace
        /// </summary>
        public bool HasMessage => !string.IsNullOrWhiteSpace(Message);

        /// <summary>
        /// True if <see cref="StackTrace"/> is not empty, <see langword="null"/> or whitespace
        /// </summary>
        public bool HasStackTrace => !string.IsNullOrWhiteSpace(StackTrace);

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Success"/>
        /// </summary>
        public bool IsSuccess => Status == ResultStatus.Success;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Warning"/>
        /// </summary>
        public bool IsWarning => Status == ResultStatus.Warning;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Cancelled"/> 
        /// </summary>
        public bool IsCancelled => Status == ResultStatus.Cancelled;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Error"/>
        /// </summary>
        public bool IsError => Status == ResultStatus.Error;

        /// <summary>
        /// Initializes a new Instance of the <see cref="Result"/> class, a status must be provided with an optional message and stack trace
        /// </summary>
        /// <param name="status">The status of the Result</param>
        /// <param name="message">The optional message explaining the Result</param>
        /// <param name="stackTrace">The optional stack trace or diagnostic output describing an error</param>
        public Result(ResultStatus status, string? message = null, string? stackTrace = null)
        {
            Status = status;

            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            if (!string.IsNullOrWhiteSpace(stackTrace))
                StackTrace = stackTrace;
        }
    }
}
