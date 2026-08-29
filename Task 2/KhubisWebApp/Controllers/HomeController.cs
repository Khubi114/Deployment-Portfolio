using Microsoft.AspNetCore.Mvc;
using KhubisWebApp.Models;
using System.Diagnostics;

namespace KhubisWebApp.Controllers;

/// <summary>
/// Home controller — handles the landing page and About page.
/// </summary>
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Returns the landing page with application metadata in a typed ViewModel.
    /// </summary>
    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            Title       = "KhubisWebApp",
            Description = "A custom ASP.NET Core MVC web application deployed to Microsoft Azure App Service.",
            DeployedOn  = "2026-08-29",
            AzureUrl    = "https://khubiswebapp-d7e4a2f8.australiasoutheast-01.azurewebsites.net",
            Features    = new[]
            {
                "ASP.NET Core MVC (.NET 8 LTS)",
                "Entity Framework Core + SQLite",
                "Individual Accounts Authentication",
                "Azure App Service (Windows, F1 Free Tier)"
            }
        };
        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
