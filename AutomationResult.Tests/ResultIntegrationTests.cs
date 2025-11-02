using NUnit.Framework;

namespace NanoDNA.AutomationResults.Tests
{
    /// <summary>
    /// Tests for the integration of <see cref="Result{T}"/> with a custom payload representing a process execution result.
    /// </summary>
    internal class ResultIntegrationTests
    {
        /// <summary>
        /// Stores the possible statuses of a process execution.
        /// </summary>
        public enum ProcessStatus
        {
            /// <summary>
            /// Indicates the process executed successfully.
            /// </summary>
            Success,

            /// <summary>
            /// Indicates the process execution failed.
            /// </summary>
            Failed,

            /// <summary>
            /// Indicates the process did not run, either due to an error or because it was not started.
            /// </summary>
            DidNotRun,
        }

        /// <summary>
        /// Represents the result of a process execution.
        /// </summary>
        public class ProcessResult
        {
            /// <summary>
            /// Gets the exit code of the process.
            /// </summary>
            public int ExitCode { get; }

            /// <summary>
            /// Indicates the status of the process execution, whether it was successful, failed, or did not run.
            /// </summary>
            public ProcessStatus Status { get; }

            /// <summary>
            /// Initializes a new instance of the <see cref="ProcessResult"/> class with the specified exit code, success status, and optional message.
            /// </summary>
            /// <param name="exitCode">The exit code of the execution</param>
            /// <param name="status">The success status of the execution</param>
            public ProcessResult(ProcessStatus status, int exitCode)
            {
                Status = status;
                ExitCode = exitCode;
            }
        }

        /// <summary>
        /// Tests the <see cref="ProcessResult"/> constructor with various <see cref="ProcessStatus"/> and exit codes.
        /// </summary>
        [Test]
        public void TestProcessResultConstructor()
        {
            ProcessResult successResult = new ProcessResult(ProcessStatus.Success, 0);
            Assert.That(successResult, Is.Not.Null);
            Assert.That(successResult.Status, Is.EqualTo(ProcessStatus.Success));
            Assert.That(successResult.ExitCode, Is.EqualTo(0));

            ProcessResult failedResult = new ProcessResult(ProcessStatus.Failed, 1);
            Assert.That(failedResult, Is.Not.Null);
            Assert.That(failedResult.Status, Is.EqualTo(ProcessStatus.Failed));
            Assert.That(failedResult.ExitCode, Is.EqualTo(1));

            ProcessResult didNotRunResult = new ProcessResult(ProcessStatus.DidNotRun, -1);
            Assert.That(didNotRunResult, Is.Not.Null);
            Assert.That(didNotRunResult.Status, Is.EqualTo(ProcessStatus.DidNotRun));
            Assert.That(didNotRunResult.ExitCode, Is.EqualTo(-1));
        }

        /// <summary>
        /// Tests the <see cref="Result{T}"/> class with a <see cref="ProcessResult"/> payload.
        /// </summary>
        [Test]
        public void TestResultWithProcessResult()
        {
            ProcessStatus status = ProcessStatus.Success;
            string message = "Process completed successfully.";

            Result<ProcessResult> result = new Result<ProcessResult>(ResultStatus.Success, new ProcessResult(status, 0), message);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Data.Status, Is.EqualTo(status));
            Assert.That(result.Data.ExitCode, Is.EqualTo(0));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(message));
        }
    }
}