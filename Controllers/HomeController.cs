using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HobbySite.Models;

namespace HobbySite.Controllers;

/// <summary>MVC controller for the hobby landing page (Mission 5 index view).</summary>
public class HomeController : Controller
{
    /// <summary>Renders the main hobby view at /Home/Index.</summary>
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
