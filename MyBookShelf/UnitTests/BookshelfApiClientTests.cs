using System.Net;
using System.Text.Json;
using MyBookShelf.McpServer;
using MyBookShelf.McpServer.Models;

namespace MyBookShelf.UnitTests;

public class BookshelfApiClientTests
{
    private static readonly string StonerJson =
        """{"id":5,"title":"Stoner","author":"John Williams","category":"Powieść obyczajowa","isbn":"9788396674821","createdAt":"2026-12-17T20:00:00Z"}""";

    private static readonly string ValidationProblemJson =
        """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Isbn":["ISBN must be a valid ISBN-10 or ISBN-13. Leave it empty if the book has no ISBN."]},"traceId":"00-abc"}""";

    private static (BookshelfApiClient Client, StubHttpMessageHandler Handler) Create(
        Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        var handler = new StubHttpMessageHandler(responder);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.test/") };
        return (new BookshelfApiClient(http), handler);
    }

    [Fact]
    public async Task GetBooksAsync_WhenApiReturnsBooks_ReturnsParsedBooks()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json(
            HttpStatusCode.OK,
            """[{"id":5,"title":"Stoner","author":"John Williams","category":"Powieść obyczajowa","isbn":"9788396674821","createdAt":"2026-12-17T20:00:00Z"},{"id":9,"title":"Pani Bovary","author":"Gustave Flaubert","category":"Powieść obyczajowa","isbn":"9788367948036","createdAt":"2026-12-17T20:00:00Z"}]"""));

        var books = await client.GetBooksAsync();

        Assert.Equal(2, books.Count);
        Assert.Equal("Stoner", books[0].Title);
        Assert.Equal("9788367948036", books[1].Isbn);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("https://api.test/api/books", handler.LastRequest.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetBookAsync_WhenBookExists_ReturnsBook()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.OK, StonerJson));

        var book = await client.GetBookAsync(5);

        Assert.Equal(5, book.Id);
        Assert.Equal("John Williams", book.Author);
        Assert.Equal("https://api.test/api/books/5", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetBookAsync_WhenBookDoesNotExist_ThrowsReadableError()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(() => client.GetBookAsync(7));

        Assert.Equal("Book 7 was not found.", ex.Message);
    }

    [Fact]
    public async Task AddBookAsync_WhenApiCreatesBook_PostsJsonAndReturnsStoredBook()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.Created, StonerJson));

        var created = await client.AddBookAsync(
            new BookInput("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821"));

        Assert.Equal(5, created.Id);
        Assert.Equal("Stoner", created.Title);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("https://api.test/api/books", handler.LastRequest.RequestUri!.ToString());
        Assert.Contains("\"title\":\"Stoner\"", handler.LastRequestBody);
        Assert.Contains("\"author\":\"John Williams\"", handler.LastRequestBody);
        Assert.Contains("\"isbn\":\"9788396674821\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task AddBookAsync_WhenApiRejectsRequest_ThrowsMessageWithFieldErrors()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.BadRequest, ValidationProblemJson));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(
            () => client.AddBookAsync(new BookInput("Stoner", "John Williams", "Powieść obyczajowa", "12345")));

        Assert.Contains("Isbn: ISBN must be a valid ISBN-10 or ISBN-13.", ex.Message);
    }

    [Fact]
    public async Task AddBookAsync_WhenApiFailsWithoutJson_ThrowsGenericMessage()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Json(HttpStatusCode.InternalServerError, "not json"));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(
            () => client.AddBookAsync(new BookInput("Stoner", "John Williams", "Powieść obyczajowa", null)));

        Assert.Equal("The API returned 500 (Internal Server Error).", ex.Message);
    }

    [Fact]
    public async Task GetBooksAsync_WhenApiIsUnreachable_ThrowsReadableError()
    {
        var (client, _) = Create(_ => throw new HttpRequestException("Connection refused"));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(() => client.GetBooksAsync());

        Assert.Contains("Could not reach the Bookshelf API at https://api.test/", ex.Message);
        Assert.Contains("Connection refused", ex.Message);
    }

    [Fact]
    public async Task UpdateBookAsync_WhenApiReturnsNoContent_SendsPutToBook()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NoContent));

        await client.UpdateBookAsync(5, new BookInput("Nowy tytuł", "John Williams", "Powieść obyczajowa", null));

        Assert.Equal(HttpMethod.Put, handler.LastRequest!.Method);
        Assert.Equal("https://api.test/api/books/5", handler.LastRequest.RequestUri!.ToString());
        using var body = JsonDocument.Parse(handler.LastRequestBody!);
        Assert.Equal("Nowy tytuł", body.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task UpdateBookAsync_WhenBookDoesNotExist_ThrowsReadableError()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(
            () => client.UpdateBookAsync(5, new BookInput("Tytuł", "Autor", "Kategoria", null)));

        Assert.Equal("Book 5 was not found.", ex.Message);
    }

    [Fact]
    public async Task DeleteBookAsync_WhenApiReturnsNoContent_SendsDeleteToBook()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NoContent));

        await client.DeleteBookAsync(3);

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("https://api.test/api/books/3", handler.LastRequest.RequestUri!.ToString());
    }

    [Fact]
    public async Task DeleteBookAsync_WhenBookDoesNotExist_ThrowsReadableError()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Empty(HttpStatusCode.NotFound));

        var ex = await Assert.ThrowsAsync<BookshelfApiException>(() => client.DeleteBookAsync(3));

        Assert.Equal("Book 3 was not found.", ex.Message);
    }
}
