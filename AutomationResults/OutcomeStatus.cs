
namespace NanoDNA.AutomationResults
{
    /// <summary>
    /// Represents the Status of a <see cref="ProcessOutcome"/>, can be <see cref="Success"/>, <see cref="Warning"/> or <see cref="Error"/>.
    /// </summary>
    public enum OutcomeStatus
    {
        /// <summary>
        /// Indicates the process completed Successfully
        /// </summary>
        Success,

        /// <summary>
        /// Indicates the process completed with non-serious Warnings
        /// </summary>
        Warning,

        /// <summary>
        /// Indicates the process completed with serious Errors
        /// </summary>
        Error
    }
}
