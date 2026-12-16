using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.UnitTests;

public class IsbnTests
{
    [Theory]
    [InlineData("978-83-287-2294-1", "9788328722941")]
    [InlineData(" 978 83 287 2294 1 ", "9788328722941")]
    [InlineData("0-306-40615-2", "0306406152")]
    [InlineData("043942089x", "043942089X")]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    public void Normalize_RemovesHyphensAndSpacesAndUpperCases(string? input, string expected)
    {
        Assert.Equal(expected, Isbn.Normalize(input));
    }

    [Theory]
    [InlineData("9788328722941")]
    [InlineData("978-83-287-2294-1")]
    [InlineData("0306406152")]
    [InlineData("043942089X")]
    public void IsValid_WhenIsbnIsCorrect_ReturnsTrue(string value)
    {
        Assert.True(Isbn.IsValid(value));
    }

    [Theory]
    [InlineData("9788328722942")]
    [InlineData("0306406153")]
    [InlineData("03064061X2")]
    [InlineData("12345")]
    [InlineData("97883287229411")]
    [InlineData("abcdefghij")]
    [InlineData("978832872294X")]
    public void IsValid_WhenIsbnIsWrong_ReturnsFalse(string value)
    {
        Assert.False(Isbn.IsValid(value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValid_WhenIsbnIsEmpty_ReturnsTrue(string? value)
    {
        // Not every book has an ISBN, so an empty value is allowed.
        Assert.True(Isbn.IsValid(value));
    }
}
