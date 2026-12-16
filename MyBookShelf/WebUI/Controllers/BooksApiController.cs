using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Data;
using MyBookShelf.WebUI.Models;
using MyBookShelf.WebUI.Validation;

namespace MyBookShelf.WebUI.Controllers;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksApiController(IBookRepository books) : ControllerBase
{
    private const string IsbnErrorMessage =
        "ISBN must be a valid ISBN-10 or ISBN-13. Leave it empty if the book has no ISBN.";

    // GET /api/books
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await books.GetAllAsync(cancellationToken);
        return Ok(items.Select(BookResponse.From));
    }

    // GET /api/books/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await books.GetByIdAsync(id, cancellationToken);
        return book is null ? NotFound() : Ok(BookResponse.From(book));
    }

    // POST /api/books
    [HttpPost]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookResponse>> Create(
        BookCreateRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequiredFields(request.Title, request.Author, request.Category);

        var isbn = Isbn.Normalize(request.Isbn);
        if (!Isbn.IsValid(isbn))
        {
            ModelState.AddModelError(nameof(request.Isbn), IsbnErrorMessage);
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var created = await books.AddAsync(
            request.Title,
            request.Author,
            request.Category,
            isbn,
            cancellationToken);

        var response = BookResponse.From(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT /api/books/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        BookUpdateRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequiredFields(request.Title, request.Author, request.Category);

        var isbn = Isbn.Normalize(request.Isbn);
        if (!Isbn.IsValid(isbn))
        {
            ModelState.AddModelError(nameof(request.Isbn), IsbnErrorMessage);
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await books.UpdateAsync(
            id,
            request.Title,
            request.Author,
            request.Category,
            isbn,
            cancellationToken);

        return updated ? NoContent() : NotFound();
    }

    // DELETE /api/books/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await books.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private void ValidateRequiredFields(string? title, string? author, string? category)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            ModelState.AddModelError("Title", "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            ModelState.AddModelError("Author", "Author is required.");
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            ModelState.AddModelError("Category", "Category is required.");
        }
    }
}
