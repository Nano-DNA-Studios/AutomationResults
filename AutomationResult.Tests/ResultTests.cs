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
            Result<string> result = new Result<string>(ResultStatus.Success, "TestData", "This is a test message");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo("TestData"));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo("This is a test message"));

            result = new Result<string>(ResultStatus.Warning, "TestData", "This is a test message");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.True);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo("TestData"));
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo("This is a test message"));

            result = new Result<string>(ResultStatus.Error, "TestData", "This is a test message");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.True);
            Assert.That(result.HasData, Is.True);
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
            Result<int> result = new Result<int>(ResultStatus.Success, 42);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Success));
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo(42));
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);

            result = new Result<int>(ResultStatus.Warning, 42);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.True);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo(42));
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);

            result = new Result<int>(ResultStatus.Error, 42);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.True);
            Assert.That(result.HasData, Is.True);
            Assert.That(result.Data, Is.EqualTo(42));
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
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));

            result = new Result(ResultStatus.Warning, testMessage);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.True);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasMessage, Is.True);
            Assert.That(result.Message, Is.EqualTo(testMessage));

            result = new Result(ResultStatus.Error, testMessage);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.True);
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
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);

            result = new Result(ResultStatus.Warning);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Warning));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.True);
            Assert.That(result.IsError, Is.False);
            Assert.That(result.HasMessage, Is.False);
            Assert.That(result.Message, Is.Null);

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsWarning, Is.False);
            Assert.That(result.IsError, Is.True);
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
            ResultStatus status = ResultStatus.Success;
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
            Result<string> resultStr = new Result<string>(status, testString, stringMessage);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Status, Is.EqualTo(status));
            Assert.That(resultStr.IsSuccess, Is.True);
            Assert.That(resultStr.IsWarning, Is.False);
            Assert.That(resultStr.IsError, Is.False);
            Assert.That(resultStr.HasData, Is.True);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.True);
            Assert.That(resultStr.Message, Is.EqualTo(stringMessage));

            Result<float> resultFloat = new Result<float>(status, testFloat, floatMessage);
            Assert.That(resultFloat, Is.Not.Null);
            Assert.That(resultFloat.Status, Is.EqualTo(status));
            Assert.That(resultFloat.IsSuccess, Is.True);
            Assert.That(resultFloat.IsWarning, Is.False);
            Assert.That(resultFloat.IsError, Is.False);
            Assert.That(resultFloat.HasData, Is.True);
            Assert.That(resultFloat.Data, Is.EqualTo(testFloat));
            Assert.That(resultFloat.HasMessage, Is.True);
            Assert.That(resultFloat.Message, Is.EqualTo(floatMessage));

            Result<int> resultInt = new Result<int>(status, testInt, intMessage);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Status, Is.EqualTo(status));
            Assert.That(resultInt.IsSuccess, Is.True);
            Assert.That(resultInt.IsWarning, Is.False);
            Assert.That(resultInt.IsError, Is.False);
            Assert.That(resultInt.HasData, Is.True);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.True);
            Assert.That(resultInt.Message, Is.EqualTo(intMessage));

            Result<double> resultDouble = new Result<double>(status, testDouble, doubleMessage);
            Assert.That(resultDouble, Is.Not.Null);
            Assert.That(resultDouble.Status, Is.EqualTo(status));
            Assert.That(resultDouble.IsSuccess, Is.True);
            Assert.That(resultDouble.IsWarning, Is.False);
            Assert.That(resultDouble.IsError, Is.False);
            Assert.That(resultDouble.HasData, Is.True);
            Assert.That(resultDouble.Data, Is.EqualTo(testDouble));
            Assert.That(resultDouble.HasMessage, Is.True);
            Assert.That(resultDouble.Message, Is.EqualTo(doubleMessage));

            Result<long> resultLong = new Result<long>(status, testLong, longMessage);
            Assert.That(resultLong, Is.Not.Null);
            Assert.That(resultLong.Status, Is.EqualTo(status));
            Assert.That(resultLong.IsSuccess, Is.True);
            Assert.That(resultLong.IsWarning, Is.False);
            Assert.That(resultLong.IsError, Is.False);
            Assert.That(resultLong.HasData, Is.True);
            Assert.That(resultLong.Data, Is.EqualTo(testLong));
            Assert.That(resultLong.HasMessage, Is.True);
            Assert.That(resultLong.Message, Is.EqualTo(longMessage));

            Result<object> resultObject = new Result<object>(status, testObject, objectMessage);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Status, Is.EqualTo(status));
            Assert.That(resultObject.IsSuccess, Is.True);
            Assert.That(resultObject.IsWarning, Is.False);
            Assert.That(resultObject.IsError, Is.False);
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
            // Define the test data for various basic types
            ResultStatus status = ResultStatus.Success;
            string testString = "TestData";
            float testFloat = 1.0f;
            int testInt = 10;
            double testDouble = 5.0;
            long testLong = 100L;
            object testObject = new object();

            // Create and Test Each Basic Type Result
            Result<string> resultStr = new Result<string>(status, testString);
            Assert.That(resultStr, Is.Not.Null);
            Assert.That(resultStr.Status, Is.EqualTo(status));
            Assert.That(resultStr.IsSuccess, Is.True);
            Assert.That(resultStr.IsWarning, Is.False);
            Assert.That(resultStr.IsError, Is.False);
            Assert.That(resultStr.HasData, Is.True);
            Assert.That(resultStr.Data, Is.EqualTo(testString));
            Assert.That(resultStr.HasMessage, Is.False);
            Assert.That(resultStr.Message, Is.Null);

            Result<float> resultFloat = new Result<float>(status, testFloat);
            Assert.That(resultFloat, Is.Not.Null);
            Assert.That(resultFloat.Status, Is.EqualTo(status));
            Assert.That(resultFloat.IsSuccess, Is.True);
            Assert.That(resultFloat.IsWarning, Is.False);
            Assert.That(resultFloat.IsError, Is.False);
            Assert.That(resultFloat.HasData, Is.True);
            Assert.That(resultFloat.Data, Is.EqualTo(testFloat));
            Assert.That(resultFloat.HasMessage, Is.False);
            Assert.That(resultFloat.Message, Is.Null);

            Result<int> resultInt = new Result<int>(status, testInt);
            Assert.That(resultInt, Is.Not.Null);
            Assert.That(resultInt.Status, Is.EqualTo(status));
            Assert.That(resultInt.IsSuccess, Is.True);
            Assert.That(resultInt.IsWarning, Is.False);
            Assert.That(resultInt.IsError, Is.False);
            Assert.That(resultInt.HasData, Is.True);
            Assert.That(resultInt.Data, Is.EqualTo(testInt));
            Assert.That(resultInt.HasMessage, Is.False);
            Assert.That(resultInt.Message, Is.Null);

            Result<double> resultDouble = new Result<double>(status, testDouble);
            Assert.That(resultDouble, Is.Not.Null);
            Assert.That(resultDouble.Status, Is.EqualTo(status));
            Assert.That(resultDouble.IsSuccess, Is.True);
            Assert.That(resultDouble.IsWarning, Is.False);
            Assert.That(resultDouble.IsError, Is.False);
            Assert.That(resultDouble.HasData, Is.True);
            Assert.That(resultDouble.Data, Is.EqualTo(testDouble));
            Assert.That(resultDouble.HasMessage, Is.False);
            Assert.That(resultDouble.Message, Is.Null);

            Result<long> resultLong = new Result<long>(status, testLong);
            Assert.That(resultLong, Is.Not.Null);
            Assert.That(resultLong.Status, Is.EqualTo(status));
            Assert.That(resultLong.IsSuccess, Is.True);
            Assert.That(resultLong.IsWarning, Is.False);
            Assert.That(resultLong.IsError, Is.False);
            Assert.That(resultLong.HasData, Is.True);
            Assert.That(resultLong.Data, Is.EqualTo(testLong));
            Assert.That(resultLong.HasMessage, Is.False);
            Assert.That(resultLong.Message, Is.Null);

            Result<object> resultObject = new Result<object>(status, testObject);
            Assert.That(resultObject, Is.Not.Null);
            Assert.That(resultObject.Status, Is.EqualTo(status));
            Assert.That(resultObject.IsSuccess, Is.True);
            Assert.That(resultObject.IsWarning, Is.False);
            Assert.That(resultObject.IsError, Is.False);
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
            Assert.That(resultComplex.IsSuccess, Is.True);
            Assert.That(resultComplex.IsWarning, Is.False);
            Assert.That(resultComplex.IsError, Is.False);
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

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsWarning, Is.False);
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

            result = new Result(ResultStatus.Error);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(ResultStatus.Error));
            Assert.That(result.IsError, Is.True);
        }
    }
}