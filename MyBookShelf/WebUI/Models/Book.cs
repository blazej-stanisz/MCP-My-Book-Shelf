namespace MyBookShelf.WebUI.Models;

public class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// ISBN-10 or ISBN-13 without hyphens. Empty when the book has no ISBN.
    /// </summary>
    public string Isbn { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
