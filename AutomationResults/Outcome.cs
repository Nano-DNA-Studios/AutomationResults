using System;

namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Outcome of a Process.
    /// Stores a <see cref="ResultStatus"/> and an optional <see cref="Exception"/> if an Error occurred.
    /// Used to return a more detailed outcome of a Process than a simple Success/Failure boolean.
    /// </summary>
    public class Outcome
    {
        /// <summary>
        /// Optional Exception that occurred during the Process, if any.
        /// Can be <see langword="null"/> if no Exception occurred.
        /// </summary>
        public Exception? Exception { get; }

        /// <summary>
        /// True if the <see cref="Exception"/> is not <see langword="null"/>
        /// </summary>
        public bool HasException => Exception is not null;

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
        /// The Status of the <see cref="Outcome"/>.
        /// Indicates a high level outcome of the process as a Success, Warning or Error.
        /// </summary>
        public ResultStatus Status { get; }

        /// <summary>
        /// Initializes a new Instance of the <see cref="Outcome"/> class, with a required <see cref="ResultStatus"/> and an optional <see cref="Exception"/>.
        /// </summary>
        /// <param name="status">The status for the <see cref="Outcome"/>, indicates high level outcome of the process </param>
        /// <param name="exception">The optional exception associated with the warning or error</param>
        public Outcome(ResultStatus status, Exception? exception = null)
        {
            Status = status;

            if (exception is not null)
                Exception = exception;
        }
    }
}