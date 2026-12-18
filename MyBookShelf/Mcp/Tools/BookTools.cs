using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using MyBookShelf.Mcp.Models;

namespace MyBookShelf.Mcp.Tools;

/// <summary>
/// MCP tools exposed to AI clients. Each tool maps to one operation of the MyBookShelf REST API.
/// The same class is used by the stdio host and by the HTTP server. Results are returned as JSON
/// (or a short confirmation) and API failures become tool errors.
/// </summary>
[McpServerToolType]
public sealed class BookTools(BookshelfApiClient api)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [McpServerTool(Name = "list_books", ReadOnly = true)]
    [Description("Lists every book on the MyBookShelf shelf. Returns a JSON array of books with id, title, author, category, isbn and createdAt.")]
    public async Task<string> ListBooks(CancellationToken cancellationToken = default)
    {
        var books = await CallAsync(() => api.GetBooksAsync(cancellationToken));
        return JsonSerializer.Serialize(books, JsonOptions);
    }

    [McpServerTool(Name = "get_book", ReadOnly = true)]
    [Description("Returns one book from the MyBookShelf shelf by its id. Returns a JSON object with id, title, author, category, isbn and createdAt.")]
    public async Task<string> GetBook(
        [Description("The id of the book, as returned by list_books.")] int id,
        CancellationToken cancellationToken = default)
    {
        var book = await CallAsync(() => api.GetBookAsync(id, cancellationToken));
        return JsonSerializer.Serialize(book, JsonOptions);
    }

    [McpServerTool(Name = "add_book")]
    [Description("Adds a new book to the MyBookShelf shelf. Returns the stored book as JSON, including its new id.")]
    public async Task<string> AddBook(
        [Description("The title of the book, for example \"Stoner\".")] string title,
        [Description("The author of the book, for example \"John Williams\".")] string author,
        [Description("The category or genre, for example \"Powieść obyczajowa\".")] string category,
        [Description("Optional ISBN-10 or ISBN-13; hyphens and spaces are allowed. Omit it when the book has no ISBN.")] string? isbn = null,
        CancellationToken cancellationToken = default)
    {
        var book = await CallAsync(
            () => api.AddBookAsync(new BookInput(title, author, category, isbn), cancellationToken));
        return JsonSerializer.Serialize(book, JsonOptions);
    }

    [McpServerTool(Name = "update_book", Idempotent = true)]
    [Description("Replaces the title, author, category and ISBN of an existing book. Returns a short confirmation.")]
    public async Task<string> UpdateBook(
        [Description("The id of the book to update.")] int id,
        [Description("The new title.")] string title,
        [Description("The new author.")] string author,
        [Description("The new category or genre.")] string category,
        [Description("The new ISBN-10 or ISBN-13; hyphens and spaces are allowed. Omit it to clear the ISBN.")] string? isbn = null,
        CancellationToken cancellationToken = default)
    {
        await CallAsync(async () =>
        {
            await api.UpdateBookAsync(id, new BookInput(title, author, category, isbn), cancellationToken);
            return true;
        });
        return $"Book {id} was updated.";
    }

    [McpServerTool(Name = "delete_book", Destructive = true, Idempotent = true)]
    [Description("Deletes a book from the MyBookShelf shelf by its id. Returns a short confirmation.")]
    public async Task<string> DeleteBook(
        [Description("The id of the book to delete.")] int id,
        CancellationToken cancellationToken = default)
    {
        await CallAsync(async () =>
        {
            await api.DeleteBookAsync(id, cancellationToken);
            return true;
        });
        return $"Book {id} was deleted.";
    }

    private static async Task<T> CallAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (BookshelfApiException ex)
        {
            // McpException reaches the client as an isError tool result with this message.
            throw new McpException(ex.Message);
        }
    }
}
