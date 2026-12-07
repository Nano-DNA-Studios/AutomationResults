using NUnit.Framework;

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
            ResultStatus status = ResultStatus.Success;
            string testData = "TestData";
            string testMessage = "This is a test message";

            Result<string> result = new Result<string>(status, testData, testMessage);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(status));
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo(testData));
            Assert.That(result.Message, Is.EqualTo(testMessage));
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class without a message.
        /// </summary>
        [Test]
        public void TestResultConstructorNoMessage()
        {
            ResultStatus status = ResultStatus.Success;
            int value = 42;

            Result<int> result = new Result<int>(status, value);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(status));
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo(value));
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class without a message.
        /// </summary>
        [Test]
        public void TestResultConstructorNoData()
        {
            string testMessage = "This is a test message";

            Result result = new Result(ResultStatus.Success, testMessage);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class without a message.
        /// </summary>
        [Test]
        public void TestResultConstructorNoDataNoMessage()
        {
            Result result = new Result(ResultStatus.Success);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);
        }

        /// <summary>
        /// Tests the Initialization of the <see cref="Result{T}"/> class with various basic types.
        /// </summary>
        [Test]
        public void TestResultConstructorBasicTypes()
        {
            ResultStatus status = ResultStatus.Success;
            string testString = "TestData";
            int testInt = 10;
            object testObject = new object();

            string stringMessage = "Testing String";
            string intMessage = "Testing Int";
            string objectMessage = "Testing Object";

            Result<string> resultStr = new Result<string>(status, testString, stringMessage);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Status, Is.EqualTo(status));
            Assert.That(resultStr.HasData, Is.True);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.True);
            Assert.That(resultStr.Message, Is.EqualTo(stringMessage));

            Result<int> resultInt = new Result<int>(status, testInt, intMessage);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Status, Is.EqualTo(status));
            Assert.That(resultInt.HasData, Is.True);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.True);
            Assert.That(resultInt.Message, Is.EqualTo(intMessage));

            Result<object> resultObject = new Result<object>(status, testObject, objectMessage);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Status, Is.EqualTo(status));
            Assert.That(resultObject.HasData, Is.True);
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
            ResultStatus status = ResultStatus.Success;
            string testString = "TestData";
            int testInt = 10;
            object testObject = new object();

            Result<string> resultStr = new Result<string>(status, testString);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Status, Is.EqualTo(status));
            Assert.That(resultStr.HasData, Is.True);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.False);
            Assert.That(resultStr.Message, Is.Null);

            Result<int> resultInt = new Result<int>(status, testInt);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Status, Is.EqualTo(status));
            Assert.That(resultInt.HasData, Is.True);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.False);
            Assert.That(resultInt.Message, Is.Null);

            Result<object> resultObject = new Result<object>(status, testObject);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Status, Is.EqualTo(status));
            Assert.That(resultObject.HasData, Is.True);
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
            Result<object> resultComplex = new Result<object>(ResultStatus.Success, complexData, message);

            // Assertions
            Assert.That(resultComplex, Is.Not.Null);
            Assert.That(resultComplex.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(resultComplex.HasData, Is.True);
            Assert.That(resultComplex.Data, Is.EqualTo(complexData));
            Assert.That(resultComplex.HasMessage, Is.True);
            Assert.That(resultComplex.Message, Is.EqualTo(message));
        }

        /// <summary>
        /// Tests the <see cref="Result.HasMessage"/> property of the <see cref="Result"/> class.
        /// </summary>
        [Test]
        public void TestResultHasMessage()
        {
            ResultStatus status = ResultStatus.Success;
            string testValue = "Test";
            string testMessage = "Test Message";

            Result<string> result = new Result<string>(status, testValue, testMessage);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));

            Result<string> resultNoMessage = new Result<string>(status, testValue);
            Assert.That(resultNoMessage, Is.Not.Null);
            Assert.That(resultNoMessage.HasData, Is.True);
            Assert.That(resultNoMessage.Data, Is.Not.Null);
            Assert.That(resultNoMessage.HasMessage, Is.False);
            Assert.That(resultNoMessage.Message, Is.Null);

            Result<string> resultNullMessage = new Result<string>(status, testValue, null);
            Assert.That(resultNullMessage, Is.Not.Null);
            Assert.That(resultNullMessage.HasData, Is.True);
            Assert.That(resultNullMessage.Data, Is.Not.Null);
            Assert.That(resultNullMessage.HasMessage, Is.False);
            Assert.That(resultNullMessage.Message, Is.Null);

            Result<string> resultEmptyString = new Result<string>(status, testValue, "");
            Assert.That(resultEmptyString, Is.Not.Null);
            Assert.That(resultEmptyString.HasData, Is.True);
            Assert.That(resultEmptyString.Data, Is.Not.Null);
            Assert.That(resultEmptyString.HasMessage, Is.False);
            Assert.That(resultEmptyString.Message, Is.Null);

            Result<string> resultWhiteSpace = new Result<string>(status, testValue, " ");
            Assert.That(resultWhiteSpace, Is.Not.Null);
            Assert.That(resultWhiteSpace.HasData, Is.True);
            Assert.That(resultWhiteSpace.Data, Is.Not.Null);
            Assert.That(resultWhiteSpace.HasMessage, Is.False);
            Assert.That(resultWhiteSpace.Message, Is.Null);
        }

        /// <summary>
        /// Tests the <see cref="Result{T}.HasData"/> property of the <see cref="Result{T}"/> class.
        /// </summary>
        [Test]
        public void TestResultHasData()
        {
            ResultStatus status = ResultStatus.Success;
            string testValue = "Test";
            string testMessage = "Test Message";

            Result<string> result = new Result<string>(status, testValue, testMessage);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));

            Result<string> resultNoData = new Result<string>(status, message: testMessage);
            Assert.That(resultNoData, Is.Not.Null);
            Assert.That(resultNoData.HasData, Is.False);
            Assert.That(resultNoData.Data, Is.Null);
            Assert.That(resultNoData.HasMessage, Is.True);
            Assert.That(resultNoData.Message, Is.EqualTo(testMessage));

            Result<string> resultNullData = new Result<string>(status, null, testMessage);
            Assert.That(resultNullData, Is.Not.Null);
            Assert.That(resultNullData.HasData, Is.False);
            Assert.That(resultNullData.Data, Is.Null);
            Assert.That(resultNullData.HasMessage, Is.True);
            Assert.That(resultNullData.Message, Is.EqualTo(testMessage));

            Result<int> resultNonNullData = new Result<int>(status, message: testMessage);
            Assert.That(resultNonNullData, Is.Not.Null);
            Assert.That(resultNonNullData.HasData, Is.True);
            Assert.That(resultNonNullData.Data, Is.EqualTo(0));
            Assert.That(resultNonNullData.HasMessage, Is.True);
            Assert.That(resultNonNullData.Message, Is.EqualTo(testMessage));
        }

        /// <summary>
        /// Tests the <see cref="Result.IsSuccess"/> property of the <see cref="Result"/> class.
        /// </summary>
        [Test]
        public void TestResultIsSuccess()
        {
            Result result = new Result(ResultStatus.Success);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsSuccess, Is.True);

            result = new Result(ResultStatus.Warning);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsSuccess, Is.False);

            result = new Result(ResultStatus.Cancelled);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Cancelled));
            Assert.That(result.IsSuccess, Is.False);

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsSuccess, Is.False);
        }

        /// <summary>
        /// Tests the <see cref="Result.IsWarning"/> property of the <see cref="Result"/> class.
        /// </summary>
        [Test]
        public void TestResultIsWarning()
        {
            Result result = new Result(ResultStatus.Success);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsWarning, Is.False);

            result = new Result(ResultStatus.Warning);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsWarning, Is.True);

            result = new Result(ResultStatus.Cancelled);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Cancelled));
            Assert.That(result.IsWarning, Is.False);

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsWarning, Is.False);
        }

        /// <summary>
        /// Tests the <see cref="Result.IsCancelled"/> property of the <see cref="Result"/> class.
        /// </summary>
        [Test]
        public void TestResultIsCancelled()
        {
            Result result = new Result(ResultStatus.Success);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsCancelled, Is.False);

            result = new Result(ResultStatus.Warning);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsCancelled, Is.False);

            result = new Result(ResultStatus.Cancelled);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Cancelled));
            Assert.That(result.IsCancelled, Is.True);

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsCancelled, Is.False);
        }

        /// <summary>
        /// Tests the <see cref="Result.IsError"/> property of the <see cref="Result"/> class.
        /// </summary>
        [Test]
        public void TestResultIsError()
        {
            Result result = new Result(ResultStatus.Success);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsError, Is.False);

            result = new Result(ResultStatus.Warning);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsError, Is.False);

            result = new Result(ResultStatus.Cancelled);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Cancelled));
            Assert.That(result.IsError, Is.False);

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsError, Is.True);
        }

        /// <summary>
        /// Tests the Initialization of <see cref="Result"/> and <see cref="Result{T}"/> with a stack trace.
        /// </summary>
        [Test]
        public void TestResultConstructorWithStackTrace()
        {
            string testMessage = "Operation failed";
            string testStackTrace = "at Program.Main() in Program.cs:line 10";

            Result result = new Result(ResultStatus.Error, testMessage, testStackTrace);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));
            Assert.That(result.HasStackTrace, Is.True);
            Assert.That(result.StackTrace, Is.EqualTo(testStackTrace));

            Result<int> typedResult = new Result<int>(ResultStatus.Error, 1, testMessage, testStackTrace);

            Assert.That(typedResult, Is.Not.Null);
            Assert.That(typedResult.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(typedResult.HasData, Is.True);
            Assert.That(typedResult.Data, Is.EqualTo(1));
            Assert.That(typedResult.HasMessage, Is.True);
            Assert.That(typedResult.Message, Is.EqualTo(testMessage));
            Assert.That(typedResult.HasStackTrace, Is.True);
            Assert.That(typedResult.StackTrace, Is.EqualTo(testStackTrace));

            Result stackTraceOnly = new Result(ResultStatus.Error, stackTrace: testStackTrace);

            Assert.That(stackTraceOnly.HasMessage, Is.False);
            Assert.That(stackTraceOnly.Message, Is.Null);
            Assert.That(stackTraceOnly.HasStackTrace, Is.True);
            Assert.That(stackTraceOnly.StackTrace, Is.EqualTo(testStackTrace));
        }

        /// <summary>
        /// Tests the <see cref="Result.HasStackTrace"/> property of the <see cref="Result"/> and <see cref="Result{T}"/> classes.
        /// </summary>
        [Test]
        public void TestResultHasStackTrace()
        {
            ResultStatus status = ResultStatus.Error;
            string testValue = "Test";
            string testMessage = "Test Message";
            string testStackTrace = "Error line 1\nError line 2";

            Result<string> result = new Result<string>(status, testValue, testMessage, testStackTrace);
            Assert.That(result.HasStackTrace, Is.True);
            Assert.That(result.StackTrace, Is.EqualTo(testStackTrace));

            Result<string> resultNoStackTrace = new Result<string>(status, testValue, testMessage);
            Assert.That(resultNoStackTrace.HasStackTrace, Is.False);
            Assert.That(resultNoStackTrace.StackTrace, Is.Null);

            Result<string> resultNullStackTrace = new Result<string>(status, testValue, testMessage, null);
            Assert.That(resultNullStackTrace.HasStackTrace, Is.False);
            Assert.That(resultNullStackTrace.StackTrace, Is.Null);

            Result<string> resultEmptyStackTrace = new Result<string>(status, testValue, testMessage, "");
            Assert.That(resultEmptyStackTrace.HasStackTrace, Is.False);
            Assert.That(resultEmptyStackTrace.StackTrace, Is.Null);

            Result<string> resultWhitespaceStackTrace = new Result<string>(status, testValue, testMessage, "   ");
            Assert.That(resultWhitespaceStackTrace.HasStackTrace, Is.False);
            Assert.That(resultWhitespaceStackTrace.StackTrace, Is.Null);

            Result baseNoStackTrace = new Result(status, testMessage);
            Assert.That(baseNoStackTrace.HasStackTrace, Is.False);
            Assert.That(baseNoStackTrace.StackTrace, Is.Null);

            Result baseWhitespaceStackTrace = new Result(status, testMessage, " ");
            Assert.That(baseWhitespaceStackTrace.HasStackTrace, Is.False);
            Assert.That(baseWhitespaceStackTrace.StackTrace, Is.Null);
        }
    }
}