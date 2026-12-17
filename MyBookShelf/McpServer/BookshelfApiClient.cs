using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MyBookShelf.McpServer.Models;

namespace MyBookShelf.McpServer;

/// <summary>
/// Raised for every API failure that should reach the model as a readable tool error:
/// validation errors (400), a missing book (404), an unreachable API or a timeout.
/// </summary>
public sealed class BookshelfApiException(string message) : Exception(message);

/// <summary>
/// Thin HTTP client over the MyBookShelf REST API (/api/books). The MCP server has no database
/// access of its own: every tool goes through the API, so validation and storage stay in one place.
/// </summary>
public sealed class BookshelfApiClient
{
    public const string DefaultBaseUrl =
        "https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;

    public BookshelfApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyList<Book>> GetBooksAsync(CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(() => _http.GetAsync("api/books", cancellationToken), cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<Book>>(JsonOptions, cancellationToken) ?? [];
    }

    public async Task<Book> GetBookAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            () => _http.GetAsync($"api/books/{id}", cancellationToken),
            cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new BookshelfApiException($"Book {id} was not found.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return (await response.Content.ReadFromJsonAsync<Book>(JsonOptions, cancellationToken))!;
    }

    public async Task<Book> AddBookAsync(BookInput input, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            () => _http.PostAsJsonAsync("api/books", input, JsonOptions, cancellationToken),
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return (await response.Content.ReadFromJsonAsync<Book>(JsonOptions, cancellationToken))!;
    }

    public async Task UpdateBookAsync(int id, BookInput input, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            () => _http.PutAsJsonAsync($"api/books/{id}", input, JsonOptions, cancellationToken),
            cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new BookshelfApiException($"Book {id} was not found.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteBookAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            () => _http.DeleteAsync($"api/books/{id}", cancellationToken),
            cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new BookshelfApiException($"Book {id} was not found.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsync(
        Func<Task<HttpResponseMessage>> send,
        CancellationToken cancellationToken)
    {
        try
        {
            return await send();
        }
        catch (HttpRequestException ex)
        {
            throw new BookshelfApiException(
                $"Could not reach the Bookshelf API at {_http.BaseAddress}: {ex.Message}");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new BookshelfApiException(
                $"The Bookshelf API at {_http.BaseAddress} did not answer within {_http.Timeout.TotalSeconds:0} seconds.");
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new BookshelfApiException(DescribeFailure(response, body));
    }

    private static string DescribeFailure(HttpResponseMessage response, string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            // ValidationProblemDetails: {"errors": {"Isbn": ["ISBN must be ..."]}}
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = new List<string>();
                foreach (var field in errors.EnumerateObject())
                {
                    foreach (var message in field.Value.EnumerateArray())
                    {
                        messages.Add($"{field.Name}: {message.GetString()}");
                    }
                }

                if (messages.Count > 0)
                {
                    return "The API rejected the request. " + string.Join(" ", messages);
                }
            }

            if (root.TryGetProperty("title", out var title) && title.GetString() is { Length: > 0 } text)
            {
                return $"The API returned {(int)response.StatusCode}: {text}";
            }
        }
        catch (JsonException)
        {
            // Not JSON: fall through to the generic message.
        }

        return $"The API returned {(int)response.StatusCode} ({response.ReasonPhrase}).";
    }
}
