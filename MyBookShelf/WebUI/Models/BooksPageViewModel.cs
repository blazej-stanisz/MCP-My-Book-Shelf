namespace MyBookShelf.WebUI.Models;

/// <summary>
/// Model of the MyShelf page: the list of books and the "Add book" form.
/// </summary>
public class BooksPageViewModel
{
    public List<Book> Books { get; set; } = [];

    public BookFormModel NewBook { get; set; } = new();

    /// <summary>
    /// True when the page is rendered again after a failed add, so the modal opens with the errors.
    /// </summary>
    public bool OpenAddModal { get; set; }
}
