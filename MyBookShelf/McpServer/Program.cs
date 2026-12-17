using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyBookShelf.McpServer;
using MyBookShelf.McpServer.Tools;

var builder = Host.CreateApplicationBuilder(args);

// stdout carries the MCP protocol messages, so every log line goes to stderr.
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

var apiBaseUrl = builder.Configuration["BOOKSHELF_API_URL"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    apiBaseUrl = BookshelfApiClient.DefaultBaseUrl;
}

builder.Services.AddSingleton(new BookshelfApiClient(new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/"),
    // The demo API in Azure scales to zero, so the first request after idle can take about 30 seconds.
    Timeout = TimeSpan.FromSeconds(90)
}));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<BookTools>();

await builder.Build().RunAsync();
