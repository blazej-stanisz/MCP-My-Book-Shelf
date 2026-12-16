namespace MyBookShelf.WebUI.Models;

public sealed record BookResponse(
    int Id,
    string Title,
    string Author,
    string Category,
    string Isbn,
    DateTime CreatedAt)
{
    public static BookResponse From(Book book) =>
        new(book.Id, book.Title, book.Author, book.Category, book.Isbn, book.CreatedAt);
}
