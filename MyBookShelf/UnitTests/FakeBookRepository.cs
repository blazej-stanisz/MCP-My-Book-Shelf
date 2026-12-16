using MyBookShelf.WebUI.Data;
using MyBookShelf.WebUI.Models;
using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.UnitTests;

public sealed class FakeBookRepository : IBookRepository
{
    private readonly List<Book> _items = [];
    private int _nextId = 1;

    public IReadOnlyList<Book> Items => _items;

    public Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_items
            .OrderBy(b => b.Title, StringComparer.Ordinal)
            .ThenBy(b => b.Id)
            .ToList());

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(b => b.Id == id));

    public Task<Book> AddAsync(
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default)
    {
        var book = new Book
        {
            Id = _nextId++,
            Title = title.Trim(),
            Author = author.Trim(),
            Category = category.Trim(),
            Isbn = Isbn.Normalize(isbn),
            CreatedAt = DateTime.UtcNow
        };

        _items.Add(book);
        return Task.FromResult(book);
    }

    public Task<bool> UpdateAsync(
        int id,
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default)
    {
        var book = _items.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return Task.FromResult(false);
        }

        book.Title = title.Trim();
        book.Author = author.Trim();
        book.Category = category.Trim();
        book.Isbn = Isbn.Normalize(isbn);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = _items.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(book is not null && _items.Remove(book));
    }
}
