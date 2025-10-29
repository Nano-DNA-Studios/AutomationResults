using System;

namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Generic Outcome of a Process.
    /// Stores a <see cref="OutcomeStatus"/> and an optional <see cref="Exception"/> if an Error occurred.
    /// Used to return a more detailed outcome of a Process than a simple Success/Failure boolean.
    /// </summary>
    public class ProcessOutcome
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
        /// True if the <see cref="Status"/> is <see cref="OutcomeStatus.Success"/>
        /// </summary>
        public bool IsSuccess => Status == OutcomeStatus.Success;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="OutcomeStatus.Warning"/>
        /// </summary>
        public bool IsWarning => Status == OutcomeStatus.Warning;

        /// <summary>
        /// True if the <see cref="Status"/> is <see cref="OutcomeStatus.Error"/>
        /// </summary>
        public bool IsError => Status == OutcomeStatus.Error;

        /// <summary>
        /// The Status of the <see cref="ProcessOutcome"/>.
        /// Indicates a high level outcome of the process as a Success, Warning or Error.
        /// </summary>
        public OutcomeStatus Status { get; }

        /// <summary>
        /// Initializes a new Instance of the <see cref="ProcessOutcome"/> class, with a required <see cref="OutcomeStatus"/> and an optional <see cref="Exception"/>.
        /// </summary>
        /// <param name="status">The status for the <see cref="ProcessOutcome"/>, indicates high level outcome of the process </param>
        /// <param name="exception">The optional exception associated with the warning or error</param>
        public ProcessOutcome(OutcomeStatus status, Exception? exception = null)
        {
            Status = status;

            if (exception is not null)
                Exception = exception;
        }
    }
}