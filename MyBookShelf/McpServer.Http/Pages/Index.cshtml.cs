using Microsoft.AspNetCore.Mvc.RazorPages;
using MyBookShelf.Mcp;

namespace MyBookShelf.McpServer.Http.Pages;

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>Public MCP endpoint of this deployment, built from the current request.</summary>
    public string EndpointUrl { get; private set; } = string.Empty;

    /// <summary>Base address of the MyBookShelf REST API the tools call.</summary>
    public string ApiUrl { get; private set; } = string.Empty;

    public void OnGet()
    {
        EndpointUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/mcp";

        var apiBaseUrl = _configuration["BOOKSHELF_API_URL"];
        ApiUrl = string.IsNullOrWhiteSpace(apiBaseUrl)
            ? BookshelfApiClient.DefaultBaseUrl
            : apiBaseUrl.TrimEnd('/');
    }
}
