using System.ComponentModel.DataAnnotations;

namespace MyBookShelf.WebUI.Models;

/// <summary>
/// Fields of the "Add book" form on the MyShelf page.
/// </summary>
public class BookFormModel
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(300, ErrorMessage = "Title can be at most 300 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(200, ErrorMessage = "Author can be at most 200 characters.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(200, ErrorMessage = "Category can be at most 200 characters.")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "ISBN")]
    [StringLength(32, ErrorMessage = "ISBN can be at most 32 characters.")]
    public string? Isbn { get; set; }
}
