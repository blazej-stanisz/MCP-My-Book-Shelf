namespace MyBookShelf.WebUI.Models;

/// <summary>
/// Data shown on the MCP page: where the MCP server lives and which REST API its tools call.
/// </summary>
public sealed class McpPageViewModel
{
    public string EndpointUrl { get; init; } = string.Empty;

    public string ApiUrl { get; init; } = string.Empty;
}
