using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.WebUI.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class McpController : Controller
{
    /// <summary>Local compose stack address used when Mcp:BaseUrl is not configured.</summary>
    public const string DefaultBaseUrl = "http://localhost:8081";

    private readonly IConfiguration _configuration;

    public McpController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("/mcp")]
    public IActionResult Index()
    {
        // Mcp:BaseUrl is the public origin of the standalone MCP server; CD sets it from the
        // mcp container app FQDN, locally appsettings.json points at the compose service.
        var baseUrl = _configuration["Mcp:BaseUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = DefaultBaseUrl;
        }

        return View(new McpPageViewModel
        {
            EndpointUrl = baseUrl.TrimEnd('/') + "/mcp",
            ApiUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}",
        });
    }
}
