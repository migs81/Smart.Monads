namespace Smart.Monads.Tests;

public class EitherTests
{
    #region Left

    [Fact]
    public void Left_WhenCreated_SetsIsLeft()
    {
        // arrange
        const string input = "Error";
        
        // act
        var result = Either<string, int>.Left(input);

        // assert
        Assert.True(result.IsLeft);
        Assert.False(result.IsRight);
    }

    [Fact]
    public void Left_WhenValueIsNull_Throws()
    {
        // arrange
        string input = null!;
        
        // act
        var result = Record.Exception(() => Either<string, int>.Left(input));
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion

    #region Right

    [Fact]
    public void Right_WhenCreated_SetsIsRight()
    {
        // arrange
        const int input = 13;
        
        // act
        var result = Either<string, int>.Right(input);
        
        // assert
        Assert.False(result.IsLeft);
        Assert.True(result.IsRight);
    }

    [Fact]
    public void Right_WhenValueIsNull_Throws()
    {
        // arrange
        string input = null!;
        
        // act
        var result = Record.Exception(() => Either<int, string>.Right(input));
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion

    #region Match
    
    [Fact]
    public void Match_WhenLeft_ReturnsLeftResult()
    {
        var result = Either<string, int>.Left("Error");

        var actual = result.Match(
            left => $"Left: {left}",
            right => $"Right: {right}");

        Assert.Equal("Left: Error", actual);
    }

    [Fact]
    public void Match_WhenRight_ReturnsRightResult()
    {
        var result = Either<string, int>.Right(42);

        var actual = result.Match(
            left => $"Left: {left}",
            right => $"Right: {right}");

        Assert.Equal("Right: 42", actual);
    }

    [Fact]
    public void Match_WhenLeft_DoesNotInvokeRightHandler()
    {
        var result = Either<string, int>.Left("Error");
        var rightInvoked = false;

        result.Match(
            left => left,
            right =>
            {
                rightInvoked = true;
                return right.ToString();
            });

        Assert.False(rightInvoked);
    }

    [Fact]
    public void Match_WhenRight_DoesNotInvokeLeftHandler()
    {
        var result = Either<string, int>.Right(42);
        var leftInvoked = false;

        result.Match(
            left =>
            {
                leftInvoked = true;
                return left;
            },
            right => right.ToString());

        Assert.False(leftInvoked);
    }

    [Fact]
    public void Match_WhenLeftHandlerIsNull_Throws()
    {
        var result = Either<string, int>.Left("Error");

        Assert.Throws<ArgumentNullException>(
            () => result.Match<string>(null!, _ => "Right"));
    }

    [Fact]
    public void Match_WhenRightHandlerIsNull_Throws()
    {
        var result = Either<string, int>.Right(42);

        Assert.Throws<ArgumentNullException>(
            () => result.Match<string>(_ => "Left", null!));
    }

    [Fact]
    public void Match_WhenNotInitialized_Throws()
    {
        var result = default(Either<string, int>);

        Assert.Throws<InvalidOperationException>(
            () => result.Match(
                left => left,
                right => right.ToString()));
    }

    #endregion
    
    #region Default
    
    [Fact]
    public void Default_WhenCreated_IsNotLeftOrRight()
    {
        var result = default(Either<string, int>);

        Assert.False(result.IsLeft);
        Assert.False(result.IsRight);
    }
    
    #endregion
}