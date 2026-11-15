using System;
using System.Diagnostics.CodeAnalysis;

namespace Smart.Monads
{
    public readonly struct Either<TLeft, TRight>
        where TLeft : notnull
        where TRight : notnull
    {
        [AllowNull] private readonly TLeft _left;
        [AllowNull] private readonly TRight _right;
        private readonly bool _isLeft;

        private Either(TLeft value)
        {
            _left = value ?? throw new ArgumentNullException(nameof(value));
            _right = default;
            _isLeft = true;
        }
        
        private Either(TRight value)
        {
            _right = value ?? throw new ArgumentNullException(nameof(value));
            _left = default;
            _isLeft = false;
        }

        public static implicit operator Either<TLeft, TRight>(TLeft result) => new(result);
        public static implicit operator Either<TLeft, TRight>(TRight error) => new(error);

        public T Match<T>(Func<TLeft, T> left, Func<TRight, T> right) => _isLeft 
            ? left(_left) 
            : right(_right);
    }
}
