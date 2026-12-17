using System.Net;
using System.Text.Json;
using ModelContextProtocol;
using MyBookShelf.McpServer;
using MyBookShelf.McpServer.Models;
using MyBookShelf.McpServer.Tools;

namespace MyBookShelf.UnitTests;

public class BookToolsTests
{
    private const string StonerJson =
        """{"id":5,"title":"Stoner","author":"John Williams","category":"Powieść obyczajowa","isbn":"9788396674821","createdAt":"2026-12-17T20:00:00Z"}""";

    private const string ValidationProblemJson =
        """{"title":"One or more validation errors occurred.","status":400,"errors":{"Isbn":["ISBN must be a valid ISBN-10 or ISBN-13."]}}""";

    private static (BookTools Tools, StubHttpMessageHandler Handler) Create(
        Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        var handler = new StubHttpMessageHandler(responder);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.test/") };
        return (new BookTools(new BookshelfApiClient(http)), handler);
    }

    [Fact]
    public async Task ListBooks_ReturnsJsonArrayOfBooks()
    {
        var (tools, _) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.OK, $"[{StonerJson}]"));

        var result = await tools.ListBooks();

        var books = JsonSerializer.Deserialize<List<Book>>(result, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var book = Assert.Single(books!);
        Assert.Equal("Stoner", book.Title);
        Assert.Contains("\"title\":\"Stoner\"", result);
    }

    [Fact]
    public async Task GetBook_WhenBookExists_ReturnsBookJson()
    {
        var (tools, handler) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.OK, StonerJson));

        var result = await tools.GetBook(5);

        Assert.Contains("\"id\":5", result);
        Assert.Equal("https://api.test/api/books/5", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetBook_WhenBookDoesNotExist_ThrowsMcpExceptionWithApiMessage()
    {
        var (tools, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<McpException>(() => tools.GetBook(999));

        Assert.Equal("Book 999 was not found.", ex.Message);
    }

    [Fact]
    public async Task AddBook_WhenRequestIsValid_ReturnsStoredBookJson()
    {
        var (tools, handler) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.Created, StonerJson));

        var result = await tools.AddBook("Stoner", "John Williams", "Powieść obyczajowa", "978-83-96674-82-1");

        var book = JsonSerializer.Deserialize<Book>(result, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(5, book!.Id);
        Assert.Equal("Stoner", book.Title);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Contains("\"isbn\":\"978-83-96674-82-1\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task AddBook_WhenIsbnIsOmitted_SendsNullIsbn()
    {
        var (tools, handler) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.Created, StonerJson));

        await tools.AddBook("Stoner", "John Williams", "Powieść obyczajowa");

        Assert.Contains("\"isbn\":null", handler.LastRequestBody);
    }

    [Fact]
    public async Task AddBook_WhenApiRejectsIsbn_ThrowsMcpExceptionWithFieldMessage()
    {
        var (tools, _) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.BadRequest, ValidationProblemJson));

        var ex = await Assert.ThrowsAsync<McpException>(
            () => tools.AddBook("Stoner", "John Williams", "Powieść obyczajowa", "12345"));

        Assert.Contains("Isbn: ISBN must be a valid ISBN-10 or ISBN-13.", ex.Message);
    }

    [Fact]
    public async Task UpdateBook_WhenBookExists_ReturnsConfirmation()
    {
        var (tools, handler) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NoContent));

        var result = await tools.UpdateBook(5, "Nowy tytuł", "John Williams", "Powieść obyczajowa", "9788396674821");

        Assert.Equal("Book 5 was updated.", result);
        Assert.Equal(HttpMethod.Put, handler.LastRequest!.Method);
        using var body = JsonDocument.Parse(handler.LastRequestBody!);
        Assert.Equal("Nowy tytuł", body.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task UpdateBook_WhenBookDoesNotExist_ThrowsMcpException()
    {
        var (tools, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<McpException>(
            () => tools.UpdateBook(999, "Tytuł", "Autor", "Kategoria"));

        Assert.Equal("Book 999 was not found.", ex.Message);
    }

    [Fact]
    public async Task DeleteBook_WhenBookExists_ReturnsConfirmation()
    {
        var (tools, handler) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NoContent));

        var result = await tools.DeleteBook(3);

        Assert.Equal("Book 3 was deleted.", result);
        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("https://api.test/api/books/3", handler.LastRequest.RequestUri!.ToString());
    }

    [Fact]
    public async Task DeleteBook_WhenBookDoesNotExist_ThrowsMcpException()
    {
        var (tools, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<McpException>(() => tools.DeleteBook(999));

        Assert.Equal("Book 999 was not found.", ex.Message);
    }
}
