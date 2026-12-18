using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MyBookShelf.WebUI.Controllers;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.UnitTests;

public class McpControllerTests
{
    private static McpController CreateController(string scheme, string host, string? baseUrl)
    {
        var settings = new Dictionary<string, string?>();
        if (baseUrl is not null)
        {
            settings["Mcp:BaseUrl"] = baseUrl;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = scheme;
        httpContext.Request.Host = new HostString(host);
        return new McpController(configuration)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    [Fact]
    public void Index_BuildsEndpointFromConfiguredBaseUrl()
    {
        var result = CreateController("https", "books.example.com", "https://mcp.example.com/").Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<McpPageViewModel>(view.Model);
        Assert.Equal("https://mcp.example.com/mcp", model.EndpointUrl);
        Assert.Equal("https://books.example.com", model.ApiUrl);
    }

    [Fact]
    public void Index_WithoutConfiguration_DefaultsToLocalMcpServer()
    {
        var result = CreateController("http", "localhost:8080", null).Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<McpPageViewModel>(view.Model);
        Assert.Equal("http://localhost:8081/mcp", model.EndpointUrl);
        Assert.Equal("http://localhost:8080", model.ApiUrl);
    }
}
