namespace MyBookShelf.McpServer.Models;

/// <summary>
/// Fields of a book sent to the API when a book is added or updated.
/// </summary>
public sealed record BookInput(string Title, string Author, string Category, string? Isbn);
