using MyBookShelf.Mcp;
using MyBookShelf.Mcp.Tools;

var builder = WebApplication.CreateBuilder(args);

var apiBaseUrl = builder.Configuration["BOOKSHELF_API_URL"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    apiBaseUrl = BookshelfApiClient.DefaultBaseUrl;
}

// Like the stdio host, this server keeps no data of its own: every tool calls the REST API.
builder.Services.AddSingleton(new BookshelfApiClient(new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/"),
    // The demo API in Azure scales to zero, so the first request after idle can take about 30 seconds.
    Timeout = TimeSpan.FromSeconds(90)
}));

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<BookTools>();

var app = builder.Build();

app.MapGet("/health", () => Results.Text("Healthy"));

// Streamable HTTP MCP endpoint: POST /mcp (JSON-RPC). No authentication, like the REST API.
// The setup guide is a page of the web app at /mcp (MCP in the main menu).
app.MapMcp("/mcp");

app.Run();
