using System;

namespace Smart.Monads
{
    public class Option<T>
    {
        #region fields

        private readonly T? _value;

        #endregion

        #region properties

        public bool IsSome { get; }

        public bool IsNone => !IsSome;

        #endregion
        
        #region constructors

        private Option(T? value)
        {
            _value = value;
            IsSome = true;
        }

        private Option()
        {
            _value = default;
            IsSome = false;
        }
        
        #endregion

        #region public methods

        public static Option<T> Some(T value) => value is null 
            ? throw new ArgumentNullException(nameof(value)) 
            : new Option<T>(value);

        public static Option<T> None() => new();
        
        public T? GetValueOrDefault() => _value;

        public T GetValueOrDefault(T defaultValue) => _value ?? defaultValue;

        public Option<TResult> Map<TResult>(Func<T, TResult> map)
        {
            ArgumentNullException.ThrowIfNull(map);

            return _value is null
                ? Option<TResult>.None()
                : Option<TResult>.Some(map(_value));
        }

        public Option<TResult> Bind<TResult>(Func<T, Option<TResult>> bind)
        {
            ArgumentNullException.ThrowIfNull(bind);

            return _value is null
                ? Option<TResult>.None()
                : bind(_value);
        }
        
        public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none)
        {
            ArgumentNullException.ThrowIfNull(some);
            ArgumentNullException.ThrowIfNull(none);

            return IsSome
                ? some(_value!)
                : none();
        }
        
        #endregion
    }
}
