using NUnit.Framework;
using System;

namespace NanoDNA.AutomationResults.Tests
{
    /// <summary>
    /// Tests for the <see cref="Outcome"/> class.
    /// </summary>
    internal class OutcomeTests
    {
        /// <summary>
        /// Tests the <see cref="Outcome"/> constructor with various <see cref="OutcomeStatus"/> and optional <see cref="Exception"/>.
        /// </summary>
        [Test]
        public void TestProcessOutcomeConstructor()
        {
            OutcomeStatus statusSuccess = OutcomeStatus.Success;
            OutcomeStatus statusWarning = OutcomeStatus.Warning;
            OutcomeStatus statusError = OutcomeStatus.Error;

            Exception warningException = new Exception("Warning occurred");
            Exception errorException = new Exception("Error occurred");

            Outcome outcomeSuccess = new Outcome(statusSuccess);
            Assert.That(outcomeSuccess, Is.Not.Null);
            Assert.That(outcomeSuccess.Status, Is.EqualTo(statusSuccess));
            Assert.That(outcomeSuccess.IsSuccess, Is.True);
            Assert.That(outcomeSuccess.IsWarning, Is.False);
            Assert.That(outcomeSuccess.IsError, Is.False);
            Assert.That(outcomeSuccess.HasException, Is.False);
            Assert.That(outcomeSuccess.Exception, Is.Null);

            Outcome outcomeWarning = new Outcome(statusWarning, warningException);
            Assert.That(outcomeWarning, Is.Not.Null);
            Assert.That(outcomeWarning.Status, Is.EqualTo(statusWarning));
            Assert.That(outcomeWarning.IsSuccess, Is.False);
            Assert.That(outcomeWarning.IsWarning, Is.True);
            Assert.That(outcomeWarning.IsError, Is.False);
            Assert.That(outcomeWarning.HasException, Is.True);
            Assert.That(outcomeWarning.Exception, Is.Not.Null);
            Assert.That(outcomeWarning.Exception.Message, Is.EqualTo(warningException.Message));

            Outcome outcomeError = new Outcome(statusError, errorException);
            Assert.That(outcomeError, Is.Not.Null);
            Assert.That(outcomeError.Status, Is.EqualTo(statusError));
            Assert.That(outcomeError.IsSuccess, Is.False);
            Assert.That(outcomeError.IsWarning, Is.False);
            Assert.That(outcomeError.IsError, Is.True);
            Assert.That(outcomeError.HasException, Is.True);
            Assert.That(outcomeError.Exception, Is.Not.Null);
            Assert.That(outcomeError.Exception.Message, Is.EqualTo(errorException.Message));
        }

        /// <summary>
        /// Tests the <see cref="Outcome"/> constructor with various <see cref="OutcomeStatus"/> and no <see cref="Exception"/>.
        /// </summary>
        [Test]
        public void TestProcessOutcomeConstructorNoException()
        {
            OutcomeStatus statusSuccess = OutcomeStatus.Success;
            OutcomeStatus statusWarning = OutcomeStatus.Warning;
            OutcomeStatus statusError = OutcomeStatus.Error;

            Outcome outcomeSuccess = new Outcome(statusSuccess);
            Assert.That(outcomeSuccess, Is.Not.Null);
            Assert.That(outcomeSuccess.Status, Is.EqualTo(statusSuccess));
            Assert.That(outcomeSuccess.IsSuccess, Is.True);
            Assert.That(outcomeSuccess.IsWarning, Is.False);
            Assert.That(outcomeSuccess.IsError, Is.False);
            Assert.That(outcomeSuccess.HasException, Is.False);
            Assert.That(outcomeSuccess.Exception, Is.Null);

            Outcome outcomeWarning = new Outcome(statusWarning);
            Assert.That(outcomeWarning, Is.Not.Null);
            Assert.That(outcomeWarning.Status, Is.EqualTo(statusWarning));
            Assert.That(outcomeWarning.IsSuccess, Is.False);
            Assert.That(outcomeWarning.IsWarning, Is.True);
            Assert.That(outcomeWarning.IsError, Is.False);
            Assert.That(outcomeWarning.HasException, Is.False);
            Assert.That(outcomeWarning.Exception, Is.Null);

            Outcome outcomeError = new Outcome(statusError);
            Assert.That(outcomeError, Is.Not.Null);
            Assert.That(outcomeError.Status, Is.EqualTo(statusError));
            Assert.That(outcomeError.IsSuccess, Is.False);
            Assert.That(outcomeError.IsWarning, Is.False);
            Assert.That(outcomeError.IsError, Is.True);
            Assert.That(outcomeError.HasException, Is.False);
            Assert.That(outcomeError.Exception, Is.Null);
        }

        /// <summary>
        /// Tests the <see cref="Outcome.HasException"/> property with various scenarios.
        /// </summary>
        [Test]
        public void TestProcessOutcomeHasException()
        {
            Exception testException = new Exception("Test exception");

            Outcome outcomeWithException = new Outcome(OutcomeStatus.Error, testException);
            Assert.That(outcomeWithException, Is.Not.Null);
            Assert.That(outcomeWithException.HasException, Is.True);
            Assert.That(outcomeWithException.Exception, Is.EqualTo(testException));

            Outcome outcomeWithoutException = new Outcome(OutcomeStatus.Success);
            Assert.That(outcomeWithoutException, Is.Not.Null);
            Assert.That(outcomeWithoutException.HasException, Is.False);
            Assert.That(outcomeWithoutException.Exception, Is.Null);

            Outcome outcomeWithNullException = new Outcome(OutcomeStatus.Success, null);
            Assert.That(outcomeWithNullException, Is.Not.Null);
            Assert.That(outcomeWithNullException.HasException, Is.False);
            Assert.That(outcomeWithNullException.Exception, Is.Null);
        }
    }
}
