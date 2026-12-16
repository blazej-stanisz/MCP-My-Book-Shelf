using System.ComponentModel.DataAnnotations;

namespace MyBookShelf.WebUI.Models;

public class BookUpdateRequest
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Optional: ISBN-10 or ISBN-13, hyphens and spaces are allowed.
    /// </summary>
    [MaxLength(32)]
    public string? Isbn { get; set; }
}
