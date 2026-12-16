using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Controllers;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.UnitTests;

public class HomeControllerTests
{
    private static HomeController CreateController(string traceId = "test-trace-id", bool databaseConnected = true)
    {
        var httpContext = new DefaultHttpContext { TraceIdentifier = traceId };
        return new HomeController(new FakeDatabaseConnectionChecker(databaseConnected))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    [Fact]
    public async Task Index_WhenDatabaseIsConnected_SetsConnectedFlag()
    {
        var controller = CreateController(databaseConnected: true);

        var result = await controller.Index(CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(true, view.ViewData["DatabaseConnected"]);
    }

    [Fact]
    public async Task Index_WhenDatabaseIsDisconnected_SetsDisconnectedFlag()
    {
        var controller = CreateController(databaseConnected: false);

        var result = await controller.Index(CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(false, view.ViewData["DatabaseConnected"]);
    }

    [Fact]
    public void Privacy_WhenCalled_ReturnsViewResult()
    {
        var result = CreateController().Privacy();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void Error_WhenCalled_ReturnsViewModelWithRequestId()
    {
        var result = CreateController("trace-123").Error();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ErrorViewModel>(view.Model);
        Assert.False(string.IsNullOrWhiteSpace(model.RequestId));
        Assert.True(model.ShowRequestId);
        Assert.Equal("trace-123", model.RequestId);
    }
}
