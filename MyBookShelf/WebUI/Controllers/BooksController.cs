using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Data;
using MyBookShelf.WebUI.Models;
using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.WebUI.Controllers;

[Route("myshelf")]
[ApiExplorerSettings(IgnoreApi = true)]
public class BooksController(IBookRepository books) : Controller
{
    // GET /myshelf
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new BooksPageViewModel
        {
            Books = await books.GetAllAsync(cancellationToken)
        };

        return View(model);
    }

    // POST /myshelf/add - form from the "Add book" modal
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(BooksPageViewModel page, CancellationToken cancellationToken)
    {
        var newBook = page.NewBook;
        var isbn = Isbn.Normalize(newBook.Isbn);

        if (!Isbn.IsValid(isbn))
        {
            ModelState.AddModelError(
                "NewBook.Isbn",
                "ISBN must be a valid ISBN-10 or ISBN-13, for example 9788328722941. Leave it empty if the book has no ISBN.");
        }

        if (!ModelState.IsValid)
        {
            // Ten sam widok z otwartym modalem, wpisanymi wartościami i komunikatami błędów.
            page.Books = await books.GetAllAsync(cancellationToken);
            page.OpenAddModal = true;
            return View("Index", page);
        }

        var created = await books.AddAsync(newBook.Title, newBook.Author, newBook.Category, isbn, cancellationToken);
        TempData["Message"] = $"\"{created.Title}\" was added to your shelf.";
        return RedirectToAction(nameof(Index));
    }
}
