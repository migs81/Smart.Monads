namespace Smart.Monads.Tests
{
    public class ResultTests
    {
        #region IsSuccess

        [Fact]
        public void IsSuccess_WhenResultIsSuccessful_ShouldReturnTrue()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = result.IsSuccess;

            // assert
            Assert.True(actual);
        }

        [Fact]
        public void IsSuccess_WhenResultIsFailure_ShouldReturnFalse()
        {
            // arrange
            Result<int> result = new Exception("Error");

            // act
            var actual = result.IsSuccess;

            // assert
            Assert.False(actual);
        }

        [Fact]
        public void IsSuccess_WhenResultIsUninitialized_ShouldReturnFalse()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = result.IsSuccess;

            // assert
            Assert.False(actual);
        }

        #endregion
        
        #region IsFailure

        [Fact]
        public void IsFailure_WhenResultIsSuccessful_ShouldReturnFalse()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = result.IsFailure;

            // assert
            Assert.False(actual);
        }

        [Fact]
        public void IsFailure_WhenResultIsFailure_ShouldReturnTrue()
        {
            // arrange
            Result<int> result = new Exception("Error");

            // act
            var actual = result.IsFailure;

            // assert
            Assert.True(actual);
        }

        #endregion

        #region Value

        [Fact]
        public void Value_WhenResultIsSuccessful_ShouldReturnValue()
        {
            // arrange
            const int expected = 13;
            Result<int> result = expected;

            // act
            var actual = result.Value;

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Value_WhenResultIsFailure_ShouldThrowStoredException()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;

            // act
            var actual = Assert.Throws<Exception>(() => _ = result.Value);

            // assert
            Assert.Same(expected, actual);
        }

        [Fact]
        public void Value_WhenResultIsUninitialized_ShouldThrowInvalidOperationException()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = Assert.Throws<InvalidOperationException>(() => _ = result.Value);

            // assert
            Assert.Equal("Result is not initialized.", actual.Message);
        }

        #endregion

        #region GetValueOrDefault

        [Fact]
        public void GetValueOrDefault_WhenResultIsSuccessful_ShouldReturnValue()
        {
            // arrange
            const int expected = 13;
            Result<int> result = expected;

            // act
            var actual = result.GetValueOrDefault();

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetValueOrDefault_WhenResultIsFailure_ShouldReturnDefaultValue()
        {
            // arrange
            Result<int> result = new Exception("Error");

            // act
            var actual = result.GetValueOrDefault();

            // assert
            Assert.Equal(default, actual);
        }

        [Fact]
        public void GetValueOrDefault_WhenResultIsSuccessful_ShouldIgnoreDefaultValue()
        {
            // arrange
            const int expected = 13;
            Result<int> result = expected;

            // act
            var actual = result.GetValueOrDefault(10);

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetValueOrDefault_WhenResultIsFailure_ShouldReturnSpecifiedDefaultValue()
        {
            // arrange
            const int expected = 10;
            Result<int> result = new Exception("Error");

            // act
            var actual = result.GetValueOrDefault(expected);

            // assert
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetValueOrThrow

        [Fact]
        public void GetValueOrThrow_WhenResultIsSuccessful_ShouldReturnValue()
        {
            // arrange
            const int expected = 13;
            Result<int> result = expected;

            // act
            var actual = result.GetValueOrThrow();

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetValueOrThrow_WhenResultIsFailure_ShouldThrowStoredException()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;

            // act
            var actual = Assert.Throws<Exception>(() => result.GetValueOrThrow());

            // assert
            Assert.Same(expected, actual);
        }

        [Fact]
        public void GetValueOrThrow_WhenResultIsUninitialized_ShouldThrowInvalidOperationException()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = Assert.Throws<InvalidOperationException>(() => result.GetValueOrThrow());

            // assert
            Assert.Equal("Result is not initialized.", actual.Message);
        }

        #endregion

        #region On

        [Fact]
        public void On_WhenResultIsSuccessful_ShouldInvokeSuccessAction()
        {
            // arrange
            const int expected = 13;
            Result<int> result = expected;
            var actual = 0;

            // act
            result.On(
                value => actual = value,
                _ => actual = -1);

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void On_WhenResultIsFailure_ShouldInvokeErrorAction()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;
            Exception? actual = null;

            // act
            result.On(
                _ => { },
                exception => actual = exception);

            // assert
            Assert.Same(expected, actual);
        }

        [Fact]
        public void On_WhenSuccessActionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.On(null!, _ => { }));

            // assert
            Assert.Equal("success", actual.ParamName);
        }

        [Fact]
        public void On_WhenErrorActionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.On(_ => { }, null!));

            // assert
            Assert.Equal("error", actual.ParamName);
        }

        [Fact]
        public void On_WhenResultIsUninitialized_ShouldInvokeErrorActionWithInvalidOperationException()
        {
            // arrange
            var result = default(Result<int>);
            Exception? actual = null;

            // act
            result.On(
                _ => { },
                exception => actual = exception);

            // assert
            Assert.IsType<InvalidOperationException>(actual);
        }

        #endregion

        #region Map

        [Fact]
        public void Map_WhenResultIsSuccessful_ShouldReturnMappedResult()
        {
            // arrange
            Result<int> result = 13;
            const string expected = "13";

            // act
            var actual = result.Map(value => value.ToString());

            // assert
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected, actual.Value);
        }

        [Fact]
        public void Map_WhenResultIsFailure_ShouldReturnFailureWithOriginalException()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;

            // act
            var actual = result.Map(value => value.ToString());

            // assert
            Assert.True(actual.IsFailure);
            Assert.Same(expected, Assert.Throws<Exception>(() => actual.GetValueOrThrow()));
        }

        [Fact]
        public void Map_WhenResultIsFailure_ShouldNotInvokeMappingFunction()
        {
            // arrange
            Result<int> result = new Exception("Error");
            var invoked = false;

            // act
            result.Map(value =>
            {
                invoked = true;
                return value.ToString();
            });

            // assert
            Assert.False(invoked);
        }

        [Fact]
        public void Map_WhenMappingFunctionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.Map<string>(null!));

            // assert
            Assert.Equal("map", actual.ParamName);
        }

        [Fact]
        public void Map_WhenMappingFunctionReturnsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.Map<string>(_ => null!));

            // assert
            Assert.Equal("value", actual.ParamName);
        }

        [Fact]
        public void Map_WhenResultIsUninitialized_ShouldReturnFailure()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = result.Map(value => value.ToString());

            // assert
            Assert.True(actual.IsFailure);
            Assert.Throws<InvalidOperationException>(() => actual.GetValueOrThrow());
        }

        #endregion

        #region Bind

        [Fact]
        public void Bind_WhenResultIsSuccessful_ShouldReturnBoundResult()
        {
            // arrange
            Result<int> result = 13;
            const string expected = "13";

            // act
            var actual = result.Bind(value => (Result<string>)value.ToString());

            // assert
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected, actual.Value);
        }

        [Fact]
        public void Bind_WhenResultIsFailure_ShouldReturnFailureWithOriginalException()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;

            // act
            var actual = result.Bind(value => (Result<string>)value.ToString());

            // assert
            Assert.True(actual.IsFailure);
            Assert.Same(expected, Assert.Throws<Exception>(() => actual.GetValueOrThrow()));
        }

        [Fact]
        public void Bind_WhenResultIsFailure_ShouldNotInvokeBindingFunction()
        {
            // arrange
            Result<int> result = new Exception("Error");
            var invoked = false;

            // act
            result.Bind(value =>
            {
                invoked = true;
                return (Result<string>)value.ToString();
            });

            // assert
            Assert.False(invoked);
        }

        [Fact]
        public void Bind_WhenBindingFunctionReturnsFailure_ShouldReturnFailure()
        {
            // arrange
            Result<int> result = 13;
            var expected = new Exception("Error");

            // act
            var actual = result.Bind(_ => (Result<string>)expected);

            // assert
            Assert.True(actual.IsFailure);
            Assert.Same(expected, Assert.Throws<Exception>(() => actual.GetValueOrThrow()));
        }

        [Fact]
        public void Bind_WhenBindingFunctionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.Bind<string>(null!));

            // assert
            Assert.Equal("bind", actual.ParamName);
        }

        [Fact]
        public void Bind_WhenResultIsUninitialized_ShouldReturnFailure()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = result.Bind(value => (Result<string>)value.ToString());

            // assert
            Assert.True(actual.IsFailure);
            Assert.Throws<InvalidOperationException>(() => actual.GetValueOrThrow());
        }

        #endregion

        #region Match

        [Fact]
        public void Match_WhenResultIsSuccessful_ShouldInvokeSuccessFunction()
        {
            // arrange
            Result<int> result = 13;
            const string expected = "Success: 13";

            // act
            var actual = result.Match(
                value => $"Success: {value}",
                exception => $"Error: {exception.Message}");

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Match_WhenResultIsFailure_ShouldInvokeFailureFunction()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;

            // act
            var actual = result.Match(
                value => $"Success: {value}",
                exception => exception.Message);

            // assert
            Assert.Equal(expected.Message, actual);
        }

        [Fact]
        public void Match_WhenResultIsFailure_ShouldPassOriginalException()
        {
            // arrange
            var expected = new Exception("Error");
            Result<int> result = expected;
            Exception? actual = null;

            // act
            result.Match(
                value => value,
                exception =>
                {
                    actual = exception;
                    return 0;
                });

            // assert
            Assert.Same(expected, actual);
        }

        [Fact]
        public void Match_WhenSuccessFunctionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.Match<int>(null!, _ => 0));

            // assert
            Assert.Equal("success", actual.ParamName);
        }

        [Fact]
        public void Match_WhenFailureFunctionIsNull_ShouldThrowArgumentNullException()
        {
            // arrange
            Result<int> result = 13;

            // act
            var actual = Assert.Throws<ArgumentNullException>(() =>
                result.Match<int>(_ => 0, null!));

            // assert
            Assert.Equal("failure", actual.ParamName);
        }

        [Fact]
        public void Match_WhenResultIsUninitialized_ShouldInvokeFailureFunction()
        {
            // arrange
            var result = default(Result<int>);

            // act
            var actual = result.Match(
                value => "Success",
                exception => exception.GetType().Name);

            // assert
            Assert.Equal(nameof(InvalidOperationException), actual);
        }

        #endregion
    }
}