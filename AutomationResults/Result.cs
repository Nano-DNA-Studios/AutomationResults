namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Result of an Operation.
    /// Stores a status within <see cref="Status"/>, payload within <see cref="Data"/> and an Optional <see cref="Message"/>
    /// </summary>
    /// <typeparam name="T">The Type of the Payload stored within <see cref="Data"/></typeparam>
    public class Result
    {
        /// <summary>
        /// Optional message that described the result (eg. note or status)
        /// Can be <see langword="null"/> or whitespace
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// The status of the Result, can be Success, Warning or Error
        /// </summary>
        public ResultStatus Status { get; }

        /// <summary>
        /// True if <see cref="Message"/> is not empty, <see langword="null"/> or whitespace
        /// </summary>
        public bool HasMessage => !string.IsNullOrWhiteSpace(Message);

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Success"/>
        /// </summary>
        public bool IsSuccess => Status == ResultStatus.Success;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Warning"/>
        /// </summary>
        public bool IsWarning => Status == ResultStatus.Warning;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="ResultStatus.Error"/>
        /// </summary>
        public bool IsError => Status == ResultStatus.Error;

        /// <summary>
        /// Initializes a new Instance of the <see cref="Result{T}"/> class, a data payload must be provided with an optional message 
        /// </summary>
        /// <param name="status">The status of the Result</param>
        /// <param name="data">The data payload for the Result</param>
        /// <param name="message">The optional message explaining the Result</param>
        public Result(ResultStatus status, string? message = null)
        {
            Status = status;

            if (!string.IsNullOrWhiteSpace(message))
                Message = message;
        }
    }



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
        /// Initializes a new Instance of the <see cref="Result{T}"/> class, a data payload must be provided with an optional message 
        /// </summary>
        /// <param name="status">The status of the Result</param>
        /// <param name="data">The data payload for the Result</param>
        /// <param name="message">The optional message explaining the Result</param>
        public Result(ResultStatus status, T? data = default, string? message = null) : base(status, message)
        {
            if (data is not null)
                Data = data;
        }
    }
}
