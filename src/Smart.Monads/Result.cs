using System;
using System.Diagnostics.CodeAnalysis;

namespace Smart.Monads
{
    public readonly struct Result<T> where T : notnull
    {
        #region fields

        private readonly T? _value;
        private readonly Exception? _exception;

        #endregion

        #region properties

        public readonly bool HasValue => _value != null;
        public readonly T Value => _value is not null ? _value : default;

        #endregion

        #region constructors

        private Result(T value)
        {
            _value = value ?? throw new ArgumentNullException(nameof(value));
            _exception = default;
            // HasValue = true;
        }
        
        private Result(Exception exception)
        {
            _exception = exception ?? throw new ArgumentNullException(nameof(exception));
            _value = default;
            // HasValue = false;
        }
        
        #endregion

        #region operator

        public static implicit operator Result<T>(T value) => new(value);
        public static implicit operator Result<T>(Exception exception) => new(exception);

        #endregion

        #region public methods

        public void On(Action<T> success, Action<Exception> error)
        {
            if (HasValue)
                success(_value);
            else
                error(_exception);
        }

        #endregion
    }
}
