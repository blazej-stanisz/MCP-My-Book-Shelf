using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyBookShelf.WebUI.Data;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.WebUI.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class HomeController : Controller
{
    private readonly IDatabaseConnectionChecker _databaseStatus;

    public HomeController(IDatabaseConnectionChecker databaseStatus)
    {
        _databaseStatus = databaseStatus;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["DatabaseConnected"] = await _databaseStatus.IsConnectedAsync(cancellationToken);
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
