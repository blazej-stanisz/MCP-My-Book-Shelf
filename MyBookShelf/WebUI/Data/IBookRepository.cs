using MyBookShelf.WebUI.Models;

namespace MyBookShelf.WebUI.Data;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Book> AddAsync(
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        int id,
        string title,
        string author,
        string category,
        string isbn,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
