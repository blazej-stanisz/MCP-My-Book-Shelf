namespace MyBookShelf.McpServer.Models;

public sealed record Book(
    int Id,
    string Title,
    string Author,
    string Category,
    string Isbn,
    DateTime CreatedAt);
