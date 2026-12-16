using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Controllers;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.UnitTests;

public class BooksApiControllerTests
{
    private static BookCreateRequest ValidCreateRequest(string title = "Nowy wspaniały świat") => new()
    {
        Title = title,
        Author = "Aldous Huxley",
        Category = "Dystopia / Science Fiction",
        Isbn = "9788328722941"
    };

    private static BookUpdateRequest ValidUpdateRequest(string title = "Nowy tytuł") => new()
    {
        Title = title,
        Author = "Aldous Huxley",
        Category = "Dystopia / Science Fiction",
        Isbn = "9788328722941"
    };

    [Fact]
    public async Task GetAll_WhenEmpty_ReturnsOkWithEmptyList()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<BookResponse>>(ok.Value);
        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAll_WhenBooksExist_ReturnsAllBooks()
    {
        var repository = new FakeBookRepository();
        await repository.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821");
        await repository.AddAsync("Pani Bovary", "Gustave Flaubert", "Powieść obyczajowa", "9788367948036");
        var controller = new BooksApiController(repository);

        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<BookResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
    }

    [Fact]
    public async Task GetById_WhenBookExists_ReturnsOkWithBook()
    {
        var repository = new FakeBookRepository();
        var book = await repository.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821");
        var controller = new BooksApiController(repository);

        var result = await controller.GetById(book.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<BookResponse>(ok.Value);
        Assert.Equal(book.Id, dto.Id);
        Assert.Equal("Stoner", dto.Title);
        Assert.Equal("John Williams", dto.Author);
        Assert.Equal("Powieść obyczajowa", dto.Category);
        Assert.Equal("9788396674821", dto.Isbn);
    }

    [Fact]
    public async Task GetById_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.GetById(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_WhenRequestIsValid_ReturnsCreatedWithBook()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.Create(ValidCreateRequest("  Stoner  "), CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<BookResponse>(created.Value);
        Assert.Equal("Stoner", dto.Title);
        Assert.True(dto.Id > 0);
        Assert.Equal(nameof(BooksApiController.GetById), created.ActionName);
    }

    [Fact]
    public async Task Create_WhenIsbnHasHyphens_StoresNormalizedIsbn()
    {
        var repository = new FakeBookRepository();
        var controller = new BooksApiController(repository);
        var request = ValidCreateRequest();
        request.Isbn = "978-83-287-2294-1";

        var result = await controller.Create(request, CancellationToken.None);

        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("9788328722941", repository.Items.Single().Isbn);
    }

    [Fact]
    public async Task Create_WhenIsbnIsEmpty_ReturnsCreatedWithEmptyIsbn()
    {
        var repository = new FakeBookRepository();
        var controller = new BooksApiController(repository);
        var request = ValidCreateRequest();
        request.Isbn = null;

        var result = await controller.Create(request, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<BookResponse>(created.Value);
        Assert.Equal(string.Empty, dto.Isbn);
    }

    [Fact]
    public async Task Create_WhenTitleIsWhitespace_ReturnsValidationProblemForTitle()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.Create(ValidCreateRequest("   "), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.True(details.Errors.ContainsKey(nameof(BookCreateRequest.Title)));
    }

    [Fact]
    public async Task Create_WhenAuthorIsWhitespace_ReturnsValidationProblemForAuthor()
    {
        var controller = new BooksApiController(new FakeBookRepository());
        var request = ValidCreateRequest();
        request.Author = " ";

        var result = await controller.Create(request, CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.True(details.Errors.ContainsKey(nameof(BookCreateRequest.Author)));
    }

    [Fact]
    public async Task Create_WhenIsbnIsInvalid_ReturnsValidationProblemForIsbn()
    {
        var repository = new FakeBookRepository();
        var controller = new BooksApiController(repository);
        var request = ValidCreateRequest();
        request.Isbn = "9788328722942";

        var result = await controller.Create(request, CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.True(details.Errors.ContainsKey(nameof(BookCreateRequest.Isbn)));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Update_WhenBookExists_ReturnsNoContentAndSavesChanges()
    {
        var repository = new FakeBookRepository();
        var book = await repository.AddAsync("Stara nazwa", "Stary autor", "Stara kategoria", "");
        var controller = new BooksApiController(repository);
        var request = ValidUpdateRequest("Nowa nazwa");
        request.Isbn = "978-83-96674-82-1";

        var result = await controller.Update(book.Id, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        var updated = repository.Items.Single();
        Assert.Equal("Nowa nazwa", updated.Title);
        Assert.Equal("Aldous Huxley", updated.Author);
        Assert.Equal("Dystopia / Science Fiction", updated.Category);
        Assert.Equal("9788396674821", updated.Isbn);
    }

    [Fact]
    public async Task Update_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.Update(999, ValidUpdateRequest(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_WhenTitleIsWhitespace_ReturnsValidationProblemForTitle()
    {
        var repository = new FakeBookRepository();
        var book = await repository.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "");
        var controller = new BooksApiController(repository);

        var result = await controller.Update(book.Id, ValidUpdateRequest("  "), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.True(details.Errors.ContainsKey(nameof(BookUpdateRequest.Title)));
        Assert.Equal("Stoner", repository.Items.Single().Title);
    }

    [Fact]
    public async Task Update_WhenIsbnIsInvalid_ReturnsValidationProblemForIsbn()
    {
        var repository = new FakeBookRepository();
        var book = await repository.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "");
        var controller = new BooksApiController(repository);
        var request = ValidUpdateRequest();
        request.Isbn = "12345";

        var result = await controller.Update(book.Id, request, CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.True(details.Errors.ContainsKey(nameof(BookUpdateRequest.Isbn)));
    }

    [Fact]
    public async Task Delete_WhenBookExists_ReturnsNoContentAndRemovesBook()
    {
        var repository = new FakeBookRepository();
        var book = await repository.AddAsync("Do usunięcia", "Autor", "Kategoria", "");
        var controller = new BooksApiController(repository);

        var result = await controller.Delete(book.Id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Delete_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var controller = new BooksApiController(new FakeBookRepository());

        var result = await controller.Delete(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
