using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MyBookShelf.WebUI.Controllers;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.UnitTests;

public class BooksControllerTests
{
    private static BooksController CreateController(FakeBookRepository books)
    {
        var httpContext = new DefaultHttpContext();
        return new BooksController(books)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new NullTempDataProvider())
        };
    }

    private static BooksPageViewModel NewPage(BookFormModel form) => new() { NewBook = form };

    [Fact]
    public async Task Index_WhenCalled_ReturnsViewWithAllBooks()
    {
        var books = new FakeBookRepository();
        await books.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821");
        await books.AddAsync("Pani Bovary", "Gustave Flaubert", "Powieść obyczajowa", "9788367948036");

        var result = await CreateController(books).Index(CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BooksPageViewModel>(view.Model);
        Assert.Equal(2, model.Books.Count);
        Assert.False(model.OpenAddModal);
    }

    [Fact]
    public async Task Add_WhenFormIsValid_AddsBookAndRedirectsToIndex()
    {
        var books = new FakeBookRepository();
        var controller = CreateController(books);
        var page = NewPage(new BookFormModel
        {
            Title = "  Nowa książka  ",
            Author = "  Jan Kowalski ",
            Category = " Powieść ",
            Isbn = "978-83-287-2294-1"
        });

        var result = await controller.Add(page, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(BooksController.Index), redirect.ActionName);
        var book = Assert.Single(books.Items);
        Assert.Equal("Nowa książka", book.Title);
        Assert.Equal("Jan Kowalski", book.Author);
        Assert.Equal("Powieść", book.Category);
        Assert.Equal("9788328722941", book.Isbn);
        Assert.Equal("\"Nowa książka\" was added to your shelf.", controller.TempData["Message"]);
    }

    [Fact]
    public async Task Add_WhenIsbnIsEmpty_AddsBookWithoutIsbn()
    {
        var books = new FakeBookRepository();
        var controller = CreateController(books);
        var page = NewPage(new BookFormModel
        {
            Title = "Książka bez ISBN",
            Author = "Autor",
            Category = "Esej",
            Isbn = ""
        });

        var result = await controller.Add(page, CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        var book = Assert.Single(books.Items);
        Assert.Equal(string.Empty, book.Isbn);
    }

    [Fact]
    public async Task Add_WhenIsbnIsInvalid_ReturnsIndexWithModalOpenAndError()
    {
        var books = new FakeBookRepository();
        var controller = CreateController(books);
        var page = NewPage(new BookFormModel
        {
            Title = "Książka",
            Author = "Autor",
            Category = "Esej",
            Isbn = "12345"
        });

        var result = await controller.Add(page, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Index", view.ViewName);
        var model = Assert.IsType<BooksPageViewModel>(view.Model);
        Assert.True(model.OpenAddModal);
        Assert.Empty(books.Items);
        Assert.True(controller.ModelState.ContainsKey("NewBook.Isbn"));
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Add_WhenModelStateIsInvalid_ReturnsIndexWithModalOpenAndReloadedBooks()
    {
        var books = new FakeBookRepository();
        await books.AddAsync("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821");
        var controller = CreateController(books);
        controller.ModelState.AddModelError("NewBook.Title", "Title is required.");
        var page = NewPage(new BookFormModel
        {
            Title = "",
            Author = "Autor",
            Category = "Esej",
            Isbn = "9788328722941"
        });

        var result = await controller.Add(page, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Index", view.ViewName);
        var model = Assert.IsType<BooksPageViewModel>(view.Model);
        Assert.True(model.OpenAddModal);
        Assert.Equal("Autor", model.NewBook.Author);
        Assert.Single(model.Books);
        Assert.Single(books.Items);
        Assert.Null(controller.TempData["Message"]);
    }
}

internal sealed class NullTempDataProvider : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
    }
}
