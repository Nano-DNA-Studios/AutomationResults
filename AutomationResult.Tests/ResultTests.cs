using NUnit.Framework;
using System;

namespace NanoDNA.AutomationResults.Tests
{
    /// <summary>
    /// Tests for the <see cref="Result{T}"/> class.
    /// </summary>
    internal class ResultTests
    {
        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class.
        /// </summary>
        [Test]
        public void TestResultConstructor()
        {
            Result<string> result = new Result<string>("TestData", "This is a test message");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Data, Is.EqualTo("TestData"));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo("This is a test message"));
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class without a message.
        /// </summary>
        [Test]
        public void TestResultConstructorNoMessage()
        {
            Result<int> result = new Result<int>(42);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Data, Is.EqualTo(42));
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with various basic types.
        /// </summary>
        [Test]
        public void TestResultConstructorBasicTypes()
        {
            // Define the test data for various basic types
            string testString = "TestData";
            float testFloat = 1.0f;
            int testInt = 10;
            double testDouble = 5.0;
            long testLong = 100L;
            object testObject = new object();

            // Define the messages for each type
            string stringMessage = "Testing String";
            string floatMessage = "Testing Float";
            string intMessage = "Testing Int";
            string doubleMessage = "Testing Double";
            string longMessage = "Testing Long";
            string objectMessage = "Testing Object";

            // Create and Test Each Basic Type Result
            Result<string> resultStr = new Result<string>(testString, stringMessage);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.True);
            Assert.That(resultStr.Message, Is.EqualTo(stringMessage));

            Result<float> resultFloat = new Result<float>(testFloat, floatMessage);
            Assert.That(resultFloat, Is.Not.Null);
            Assert.That(resultFloat.Data, Is.EqualTo(testFloat));
            Assert.That(resultFloat.HasMessage, Is.True);
            Assert.That(resultFloat.Message, Is.EqualTo(floatMessage));

            Result<int> resultInt = new Result<int>(testInt, intMessage);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.True);
            Assert.That(resultInt.Message, Is.EqualTo(intMessage));

            Result<double> resultDouble = new Result<double>(testDouble, doubleMessage);
            Assert.That(resultDouble, Is.Not.Null);
            Assert.That(resultDouble.Data, Is.EqualTo(testDouble));
            Assert.That(resultDouble.HasMessage, Is.True);
            Assert.That(resultDouble.Message, Is.EqualTo(doubleMessage));

            Result<long> resultLong = new Result<long>(testLong, longMessage);
            Assert.That(resultLong, Is.Not.Null);
            Assert.That(resultLong.Data, Is.EqualTo(testLong));
            Assert.That(resultLong.HasMessage, Is.True);
            Assert.That(resultLong.Message, Is.EqualTo(longMessage));

            Result<object> resultObject = new Result<object>(testObject, objectMessage);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Data, Is.EqualTo(testObject));
            Assert.That(resultObject.HasMessage, Is.True);
            Assert.That(resultObject.Message, Is.EqualTo(objectMessage));
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with various basic types without messages.
        /// </summary>
        [Test]
        public void TestResultConstructorBasicTypesNoMessage()
        {
            // Define the test data for various basic types
            string testString = "TestData";
            float testFloat = 1.0f;
            int testInt = 10;
            double testDouble = 5.0;
            long testLong = 100L;
            object testObject = new object();

            // Create and Test Each Basic Type Result
            Result<string> resultStr = new Result<string>(testString);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.False);
            Assert.That(resultStr.Message, Is.Null);

            Result<float> resultFloat = new Result<float>(testFloat);
            Assert.That(resultFloat, Is.Not.Null);
            Assert.That(resultFloat.Data, Is.EqualTo(testFloat));
            Assert.That(resultFloat.HasMessage, Is.False);
            Assert.That(resultFloat.Message, Is.Null);

            Result<int> resultInt = new Result<int>(testInt);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.False);
            Assert.That(resultInt.Message, Is.Null);

            Result<double> resultDouble = new Result<double>(testDouble);
            Assert.That(resultDouble, Is.Not.Null);
            Assert.That(resultDouble.Data, Is.EqualTo(testDouble));
            Assert.That(resultDouble.HasMessage, Is.False);
            Assert.That(resultDouble.Message, Is.Null);

            Result<long> resultLong = new Result<long>(testLong);
            Assert.That(resultLong, Is.Not.Null);
            Assert.That(resultLong.Data, Is.EqualTo(testLong));
            Assert.That(resultLong.HasMessage, Is.False);
            Assert.That(resultLong.Message, Is.Null);

            Result<object> resultObject = new Result<object>(testObject);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Data, Is.EqualTo(testObject));
            Assert.That(resultObject.HasMessage, Is.False);
            Assert.That(resultObject.Message, Is.Null);
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with a complex type.
        /// </summary>
        [Test]
        public void TestResultConstructorComplexType()
        {
            string name = "Test";
            int value = 123;
            bool isActive = true;

            // Define a complex type
            object complexData = new
            {
                Name = name,
                Value = value,
                IsActive = isActive
            };

            string message = "Testing Complex Type";

            // Create Result with complex type
            Result<object> resultComplex = new Result<object>(complexData, message);

            // Assertions
            Assert.That(resultComplex, Is.Not.Null);
            Assert.That(resultComplex.Data, Is.EqualTo(complexData));
            Assert.That(resultComplex.HasMessage, Is.True);
            Assert.That(resultComplex.Message, Is.EqualTo(message));
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with a <see cref="ProcessOutcome"/> type.
        /// </summary>
        [Test]
        public void TestResultConstructorProcessOutcome()
        {
            string testWarning = "Test Warning";
            string testError = "Test Error";

            string successMessage = "Process completed successfully";
            string warningMessage = "Process completed with warnings";
            string errorMessage = "Process failed with errors";

            Exception warningException = new Exception(testWarning);
            Exception errorException = new Exception(testError);

            ProcessOutcome processOutcomeSuccess = new ProcessOutcome(OutcomeStatus.Success);
            ProcessOutcome processOutcomeWarning = new ProcessOutcome(OutcomeStatus.Warning, warningException);
            ProcessOutcome processOutcomeError = new ProcessOutcome(OutcomeStatus.Error, errorException);

            // Create Results with ProcessOutcome
            Result<ProcessOutcome> resultSuccess = new Result<ProcessOutcome>(processOutcomeSuccess, successMessage);
            Assert.That(resultSuccess, Is.Not.Null);
            Assert.That(resultSuccess.Data, Is.EqualTo(processOutcomeSuccess));
            Assert.That(resultSuccess.HasMessage, Is.True);
            Assert.That(resultSuccess.Message, Is.EqualTo(successMessage));
            Assert.That(resultSuccess.Data.Status, Is.EqualTo(OutcomeStatus.Success));
            Assert.That(resultSuccess.Data.HasException, Is.False);
            Assert.That(resultSuccess.Data.Exception, Is.EqualTo(null));
            Assert.That(resultSuccess.Data.IsSuccess, Is.True);
            Assert.That(resultSuccess.Data.IsWarning, Is.False);
            Assert.That(resultSuccess.Data.IsError, Is.False);

            Result<ProcessOutcome> resultWarning = new Result<ProcessOutcome>(processOutcomeWarning, warningMessage);
            Assert.That(resultWarning, Is.Not.Null);
            Assert.That(resultWarning.Data, Is.EqualTo(processOutcomeWarning));
            Assert.That(resultWarning.HasMessage, Is.True);
            Assert.That(resultWarning.Message, Is.EqualTo(warningMessage));
            Assert.That(resultWarning.Data.Status, Is.EqualTo(OutcomeStatus.Warning));
            Assert.That(resultWarning.Data.HasException, Is.True);
            Assert.That(resultWarning.Data.Exception, Is.EqualTo(warningException));
            Assert.That(resultWarning.Data.IsSuccess, Is.False);
            Assert.That(resultWarning.Data.IsWarning, Is.True);
            Assert.That(resultWarning.Data.IsError, Is.False);

            Result<ProcessOutcome> resultError = new Result<ProcessOutcome>(processOutcomeError, errorMessage);
            Assert.That(resultError, Is.Not.Null);
            Assert.That(resultError.Data, Is.EqualTo(processOutcomeError));
            Assert.That(resultError.HasMessage, Is.True);
            Assert.That(resultError.Message, Is.EqualTo(errorMessage));
            Assert.That(resultError.Data.Status, Is.EqualTo(OutcomeStatus.Error));
            Assert.That(resultError.Data.HasException, Is.True);
            Assert.That(resultError.Data.Exception, Is.EqualTo(errorException));
            Assert.That(resultError.Data.IsSuccess, Is.False);
            Assert.That(resultError.Data.IsWarning, Is.False);
            Assert.That(resultError.Data.IsError, Is.True);
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with a <see cref="ProcessOutcome"/> type without messages.
        /// </summary>
        [Test]
        public void TestResultConstructorProcessOutcomeNoMessage()
        {
            string testWarning = "Test Warning";
            string testError = "Test Error";

            Exception warningException = new Exception(testWarning);
            Exception errorException = new Exception(testError);

            ProcessOutcome processOutcomeSuccess = new ProcessOutcome(OutcomeStatus.Success);
            ProcessOutcome processOutcomeWarning = new ProcessOutcome(OutcomeStatus.Warning, warningException);
            ProcessOutcome processOutcomeError = new ProcessOutcome(OutcomeStatus.Error, errorException);

            // Create Results with ProcessOutcome
            Result<ProcessOutcome> resultSuccess = new Result<ProcessOutcome>(processOutcomeSuccess);
            Assert.That(resultSuccess, Is.Not.Null);
            Assert.That(resultSuccess.Data, Is.EqualTo(processOutcomeSuccess));
            Assert.That(resultSuccess.HasMessage, Is.False);
            Assert.That(resultSuccess.Message, Is.Null);
            Assert.That(resultSuccess.Data.Status, Is.EqualTo(OutcomeStatus.Success));
            Assert.That(resultSuccess.Data.HasException, Is.False);
            Assert.That(resultSuccess.Data.Exception, Is.EqualTo(null));
            Assert.That(resultSuccess.Data.IsSuccess, Is.True);
            Assert.That(resultSuccess.Data.IsWarning, Is.False);
            Assert.That(resultSuccess.Data.IsError, Is.False);

            Result<ProcessOutcome> resultWarning = new Result<ProcessOutcome>(processOutcomeWarning);
            Assert.That(resultWarning, Is.Not.Null);
            Assert.That(resultWarning.Data, Is.EqualTo(processOutcomeWarning));
            Assert.That(resultWarning.HasMessage, Is.False);
            Assert.That(resultWarning.Message, Is.Null);
            Assert.That(resultWarning.Data.Status, Is.EqualTo(OutcomeStatus.Warning));
            Assert.That(resultWarning.Data.HasException, Is.True);
            Assert.That(resultWarning.Data.Exception, Is.EqualTo(warningException));
            Assert.That(resultWarning.Data.IsSuccess, Is.False);
            Assert.That(resultWarning.Data.IsWarning, Is.True);
            Assert.That(resultWarning.Data.IsError, Is.False);

            Result<ProcessOutcome> resultError = new Result<ProcessOutcome>(processOutcomeError);
            Assert.That(resultError, Is.Not.Null);
            Assert.That(resultError.Data, Is.EqualTo(processOutcomeError));
            Assert.That(resultError.HasMessage, Is.False);
            Assert.That(resultError.Message, Is.Null);
            Assert.That(resultError.Data.Status, Is.EqualTo(OutcomeStatus.Error));
            Assert.That(resultError.Data.HasException, Is.True);
            Assert.That(resultError.Data.Exception, Is.EqualTo(errorException));
            Assert.That(resultError.Data.IsSuccess, Is.False);
            Assert.That(resultError.Data.IsWarning, Is.False);
            Assert.That(resultError.Data.IsError, Is.True);
        }

        /// <summary>
        /// Tests the <see cref="Result{T}.HasMessage"/> property of the <see cref="Result{T}"/> class.
        /// </summary>
        [Test]
        public void TestResultHasMessage()
        {
            string testValue = "Test";
            string testMessage = "Test Message";

            Result<string> result = new Result<string>(testValue, testMessage);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));
            
            Result<string> resultNoMessage = new Result<string>(testValue);
            Assert.That(resultNoMessage, Is.Not.Null);
            Assert.That(resultNoMessage.HasMessage, Is.False);
            Assert.That(resultNoMessage.Message, Is.Null);

            Result<string> resultNullMessage = new Result<string>(testValue, null);
            Assert.That(resultNullMessage, Is.Not.Null);
            Assert.That(resultNullMessage.HasMessage, Is.False);
            Assert.That(resultNullMessage.Message, Is.Null);

            Result<string> resultEmptyString = new Result<string>(testValue, "");
            Assert.That(resultEmptyString, Is.Not.Null);
            Assert.That(resultEmptyString.HasMessage, Is.False);
            Assert.That(resultEmptyString.Message, Is.Null);

            Result<string> resultWhiteSpace = new Result<string>(testValue, " ");
            Assert.That(resultWhiteSpace, Is.Not.Null);
            Assert.That(resultWhiteSpace.HasMessage, Is.False);
            Assert.That(resultWhiteSpace.Message, Is.Null);
        }
    }
}