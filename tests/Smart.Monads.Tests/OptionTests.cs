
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
        Assert.NotNull(option.GetValueOrDefault("test"));
        Assert.Equal(input, option.GetValueOrDefault());
    }
    
    [Fact]
    public void Some_WhenInputIsNull_Throws()
    {
        // arrange
        string? input = null;

        // act
        var record = Record.Exception(() => Option<string>.Some(input!));

        // assert
        Assert.IsType<ArgumentNullException>(record);
    }
    
    #endregion
    
    #region None

    [Fact]
    public void None_ReturnsDefaultValue()
    {
        // arrange
        
        // act
        var option = Option<string>.None();
        
        // assert
        Assert.True(option.IsNone);
        Assert.False(option.IsSome);
        Assert.Null(option.GetValueOrDefault());
        Assert.Equal("test", option.GetValueOrDefault("test"));
    }

    #endregion
    
    #region Map
    
    [Fact]
    public void Map_WhenOptionIsSome_ReturnsMappedValue()
    {
        // arrange
        var option = Option<string>.Some("test");

        // act
        var result = option.Map(value => value.Length);

        // assert
        Assert.True(result.IsSome);
        Assert.Equal(4, result.GetValueOrDefault());
    }

    [Fact]
    public void Map_WhenOptionIsNone_ReturnsNone()
    {
        // arrange
        var option = Option<string>.None();

        // act
        var result = option.Map(value => value.Length);

        // assert
        Assert.True(result.IsNone);
    }
    
    [Fact]
    public void Map_WhenMapIsNull_ThrowsArgumentNullException()
    {
        // arrange
        var option = Option<string>.Some("test");

        // act
        var result = Record.Exception(() => option.Map<int>(null!));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    #endregion
    
    #region Bind
    
    #endregion
    
    #region Match
    
    #endregion
}