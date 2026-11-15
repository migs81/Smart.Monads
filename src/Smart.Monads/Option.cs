using System;
using System.Collections.Generic;
using System.Text;

namespace Smart.Monads
{
    public class Person(string firstName, Option<string> lastName)
    {
        public string FirstName { get; } = firstName;
        public Option<string> LastName { get; } = lastName;
    }

    public static class TestClass
    {
        public static void Test()
        {
            Person p1 = new Person("John", Option<string>.Some("Doe"));
            Person p2 = new Person("John", Option<string>.None());
        }
    }
    
    public class Option<T>
    {
        #region fields

        private readonly T? _value;

        #endregion

        #region properties

        public bool IsSome => _value is not null;

        public bool IsNone => _value is null;

        #endregion
        
        #region constructors

        private Option(T? value) => _value = value;
        
        #endregion

        #region public methods

        public static Option<T> Some(T value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return new Option<T>(value);
        }
        
        public static Option<T> None() => new(default);
        
        public Option<TResult> Map<TResult>(Func<T, TResult> map)
        {
            ArgumentNullException.ThrowIfNull(map);

            return _value is null
                ? Option<TResult>.None()
                : Option<TResult>.Some(map(_value));
        }

        public T? GetValueOrDefault() => _value;

        public T GetValueOrDefault(T defaultValue) =>
            _value ?? defaultValue;

        #endregion
    }
}
