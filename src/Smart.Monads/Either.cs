using System;
using System.Diagnostics.CodeAnalysis;

namespace Smart.Monads;

public readonly struct Either<TLeft, TRight>
    where TLeft : notnull
    where TRight : notnull
{
    #region fields

    [AllowNull] private readonly TLeft _left;
    [AllowNull] private readonly TRight _right;
    private readonly bool _isLeft;
    private readonly bool _isInitialized;

    #endregion

    #region properties

    public bool IsLeft => _isInitialized && _isLeft;

    public bool IsRight => _isInitialized && !_isLeft;

    #endregion
    
    #region constructors

    private Either(TLeft value)
    {
        ArgumentNullException.ThrowIfNull(value);

        _left = value;
        _right = default;
        _isLeft = true;
        _isInitialized = true;
    }

    private Either(TRight value)
    {
        ArgumentNullException.ThrowIfNull(value);

        _left = default;
        _right = value;
        _isLeft = false;
        _isInitialized = true;
    }

    #endregion

    #region operators

    public static implicit operator Either<TLeft, TRight>(TLeft value) => Left(value);

    public static implicit operator Either<TLeft, TRight>(TRight value) => Right(value);

    #endregion
    
    #region public methods

    public static Either<TLeft, TRight> Left(TLeft value) => new(value);

    public static Either<TLeft, TRight> Right(TRight value) => new(value);

    
    public T Match<T>(
        Func<TLeft, T> left,
        Func<TRight, T> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (!_isInitialized)
            throw new InvalidOperationException("Either is not initialized.");

        return _isLeft
            ? left(_left)
            : right(_right);
    }
    
    #endregion
}