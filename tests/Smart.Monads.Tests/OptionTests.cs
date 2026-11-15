namespace Smart.Monads.Tests;

public class OptionTests
{
    #region Some
    
    [Fact]
    public void Some_WhenInputIsNotNull_ReturnsValue()
    {
        // arrange
        const string input = "test";

        // act
        var option = Option<string>.Some(input);

        // assert
        Assert.True(option.IsSome);
        Assert.False(option.IsNone);
        Assert.NotNull(option.GetValueOrDefault());
        Assert.Equal(input, option.GetValueOrDefault());
    }
    
    [Fact]
    public void Some_WhenInputIsNull_Throws()
    {
        // arrange
        string? input = null;

        // act
        var record = Record.Exception(() => Option<string>.Some(input));

        // assert
        Assert.IsType<ArgumentNullException>(record);
    }
    
    #endregion
}