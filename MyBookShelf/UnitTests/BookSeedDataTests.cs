using MyBookShelf.WebUI.Data;
using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.UnitTests;

public class BookSeedDataTests
{
    [Fact]
    public void Books_ContainsNineBooks()
    {
        Assert.Equal(9, BookSeedData.Books.Count);
    }

    [Fact]
    public void Books_AllHaveRequiredFieldsAndEditionInfo()
    {
        foreach (var seed in BookSeedData.Books)
        {
            Assert.False(string.IsNullOrWhiteSpace(seed.Title));
            Assert.False(string.IsNullOrWhiteSpace(seed.Author));
            Assert.False(string.IsNullOrWhiteSpace(seed.Category));
            Assert.False(string.IsNullOrWhiteSpace(seed.Publisher));
            Assert.True(seed.Year > 1900);
        }
    }

    [Fact]
    public void Books_AllHaveValidAndUniqueIsbn()
    {
        foreach (var seed in BookSeedData.Books)
        {
            Assert.True(Isbn.IsValid(seed.Isbn), $"ISBN {seed.Isbn} of '{seed.Title}' is not valid.");
        }

        var distinct = BookSeedData.Books.Select(b => b.Isbn).Distinct().Count();
        Assert.Equal(BookSeedData.Books.Count, distinct);
    }

    [Fact]
    public void CreateBooks_MapsEverySeedAndSetsCreatedAt()
    {
        var books = BookSeedData.CreateBooks();

        Assert.Equal(BookSeedData.Books.Count, books.Count);
        Assert.All(books, b => Assert.NotEqual(default, b.CreatedAt));
        for (var i = 0; i < books.Count; i++)
        {
            Assert.Equal(BookSeedData.Books[i].Title, books[i].Title);
            Assert.Equal(BookSeedData.Books[i].Author, books[i].Author);
            Assert.Equal(BookSeedData.Books[i].Category, books[i].Category);
            Assert.Equal(BookSeedData.Books[i].Isbn, books[i].Isbn);
        }
    }
}
