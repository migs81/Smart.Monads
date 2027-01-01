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
        // arrange
        var result = Either<string, int>.Left("Error");

        // act
        var actual = result.Match(left => $"Left: {left}", right => $"Right: {right}");

        // assert
        Assert.Equal("Left: Error", actual);
    }

    [Fact]
    public void Match_WhenRight_ReturnsRightResult()
    {
        // arrange
        var result = Either<string, int>.Right(13);

        // act
        var actual = result.Match(left => $"Left: {left}", right => $"Right: {right}");

        // assert
        Assert.Equal("Right: 13", actual);
    }

    [Fact]
    public void Match_WhenLeft_DoesNotInvokeRightHandler()
    {
        // arrange
        var result = Either<string, int>.Left("Error");
        var rightInvoked = false;

        // act
        result.Match(left => left, right =>
            {
                rightInvoked = true;
                return right.ToString();
            });

        // assert
        Assert.False(rightInvoked);
    }

    [Fact]
    public void Match_WhenRight_DoesNotInvokeLeftHandler()
    {
        // arrange
        var result = Either<string, int>.Right(13);
        var leftInvoked = false;

        // act
        result.Match(left =>
            {
                leftInvoked = true;
                return left;
            },
            right => right.ToString());

        // assert
        Assert.False(leftInvoked);
    }

    [Fact]
    public void Match_WhenLeftHandlerIsNull_Throws()
    {
        // arrange
        var result = Either<string, int>.Left("Error");

        // act
        var record = Record.Exception(() => result.Match<string>(null!, _ => "Right"));
        
        // assert
        Assert.IsType<ArgumentNullException>(record);
    }

    [Fact]
    public void Match_WhenRightHandlerIsNull_Throws()
    {
        // arrange
        var result = Either<string, int>.Right(13);

        // act
        var record = Record.Exception(() => result.Match<string>(_ => "Left", null!));
        
        // assert
        Assert.IsType<ArgumentNullException>(record);
    }

    [Fact]
    public void Match_WhenNotInitialized_Throws()
    {
        // arrange
        var result = default(Either<string, int>);

        // act
        var record = Record.Exception(() => result.Match(
            left => left,
            right => right.ToString()));
        
        // assert
        Assert.IsType<InvalidOperationException>(record);
    }

    #endregion
    
    #region Default
    
    [Fact]
    public void Default_WhenCreated_IsNotLeftOrRight()
    {
        // act
        var result = default(Either<string, int>);
        
        // assert
        Assert.False(result.IsLeft);
        Assert.False(result.IsRight);
    }
    
    #endregion
}