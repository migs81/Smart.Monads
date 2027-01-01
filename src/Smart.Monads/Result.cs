using System;

namespace Smart.Monads
{
    public readonly struct Result<T> where T : notnull
    {
        #region fields

        private readonly T? _value;
        private readonly Exception? _exception;

        #endregion

        #region properties

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public T Value => GetValueOrThrow();

        #endregion

        #region constructors

        private Result(T value)
        {
            _value = value ?? throw new ArgumentNullException(nameof(value));
            _exception = null;
            IsSuccess = true;
        }
        
        private Result(Exception exception)
        {
            _exception = exception ?? throw new ArgumentNullException(nameof(exception));
            _value = default;
            IsSuccess = false;
        }
        
        #endregion

        #region operator

        public static implicit operator Result<T>(T value) => new(value);
        public static implicit operator Result<T>(Exception exception) => new(exception);

        #endregion

        #region public methods

        /// <summary>
        /// Gets the value if the result represents a success; otherwise, returns the default value of <typeparamref name="T"/>.
        /// </summary>
        /// <returns>The value if successful; otherwise, the default value of <typeparamref name="T"/>.</returns>
        public T GetValueOrDefault() => IsSuccess ? _value! : default!;

        /// <summary>
        /// Gets the value if the result represents a success; otherwise, returns the specified default value.
        /// </summary>
        /// <param name="defaultValue">The value to return if the result represents a failure.</param>
        /// <returns>The value if successful; otherwise, <paramref name="defaultValue"/>.</returns>
        public T GetValueOrDefault(T defaultValue) => IsSuccess ? _value! : defaultValue;

        /// <summary>
        /// Gets the value if the result represents a success; otherwise, throws the stored exception.
        /// </summary>
        /// <returns>The value if the result represents a success.</returns>
        /// <exception cref="Exception">The result represents a failure.</exception>
        /// <exception cref="InvalidOperationException">The result is not initialized.</exception>
        public T GetValueOrThrow() => IsSuccess ? _value! : throw GetException();
        
        /// <summary>
        /// Executes the specified action depending on whether the result represents a success or a failure.
        /// </summary>
        /// <param name="success">The action to execute if the result represents a success.</param>
        /// <param name="error">The action to execute if the result represents a failure.</param>
        /// <exception cref="ArgumentNullException"><paramref name="success"/> or <paramref name="error"/> is <see langword="null"/>.</exception>
        public void On(Action<T> success, Action<Exception> error)
        {
            _ = success ?? throw new ArgumentNullException(nameof(success));
            _ = error ?? throw new ArgumentNullException(nameof(error));

            if (IsSuccess)
                success(_value!);
            else
                error(GetException());
        }

        /// <summary>
        /// Transforms the value of a successful result using the specified mapping function.
        /// </summary>
        /// <typeparam name="TResult">The type of the resulting value.</typeparam>
        /// <param name="map">The function to apply to the value if the result represents a success.</param>
        /// <returns>A new successful result containing the transformed value, or a failed result if the current result represents a failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="map"/> is <see langword="null"/>.</exception>
        public Result<TResult> Map<TResult>(Func<T, TResult> map) where TResult : notnull
        {
            _ = map ?? throw new ArgumentNullException(nameof(map));

            return IsSuccess
                ? new Result<TResult>(map(_value!))
                : new Result<TResult>(GetException());
        }

        /// <summary>
        /// Binds the value of a successful result to the specified function.
        /// </summary>
        /// <typeparam name="TResult">The type of the resulting value.</typeparam>
        /// <param name="bind">The function to apply to the value if the result represents a success.</param>
        /// <returns>The result returned by the binding function, or a failed result if the current result represents a failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="bind"/> is <see langword="null"/>.</exception>
        public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> bind) where TResult : notnull
        {
            _ = bind ?? throw new ArgumentNullException(nameof(bind));

            return IsSuccess
                ? bind(_value!)
                : new Result<TResult>(GetException());
        }

        /// <summary>
        /// Executes the specified function depending on whether the result represents a success or a failure.
        /// </summary>
        /// <typeparam name="TResult">The type of the value returned by the functions.</typeparam>
        /// <param name="success">The function to execute if the result represents a success.</param>
        /// <param name="failure">The function to execute if the result represents a failure.</param>
        /// <returns>The value returned by the executed function.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="success"/> or <paramref name="failure"/> is <see langword="null"/>.</exception>
        public TResult Match<TResult>(Func<T, TResult> success, Func<Exception, TResult> failure)
        {
            _ = success ?? throw new ArgumentNullException(nameof(success));
            _ = failure ?? throw new ArgumentNullException(nameof(failure));

            return IsSuccess
                ? success(_value!)
                : failure(GetException());
        }

        #endregion

        #region private methods

        private Exception GetException() =>
            _exception ?? new InvalidOperationException("Result is not initialized.");

        #endregion
    }
}
