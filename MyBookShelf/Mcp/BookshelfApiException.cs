namespace MyBookShelf.Mcp;

/// <summary>
/// Raised for every API failure that should reach the model as a readable tool error:
/// validation errors (400), a missing book (404), an unreachable API or a timeout.
/// </summary>
public sealed class BookshelfApiException(string message) : Exception(message);
