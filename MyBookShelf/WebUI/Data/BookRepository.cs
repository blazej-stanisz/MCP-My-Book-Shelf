using Microsoft.EntityFrameworkCore;
using MyBookShelf.WebUI.Models;
using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.WebUI.Data;

public class BookRepository(AppDbContext db) : IBookRepository
{
    public Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Books
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

    public async Task<Book> AddAsync(
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default)
    {
        var book = new Book
        {
            Title = title.Trim(),
            Author = author.Trim(),
            Category = category.Trim(),
            Isbn = Isbn.Normalize(isbn),
            CreatedAt = DateTime.UtcNow
        };

        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<bool> UpdateAsync(
        int id,
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (book is null)
        {
            return false;
        }

        book.Title = title.Trim();
        book.Author = author.Trim();
        book.Category = category.Trim();
        book.Isbn = Isbn.Normalize(isbn);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (book is null)
        {
            return false;
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
