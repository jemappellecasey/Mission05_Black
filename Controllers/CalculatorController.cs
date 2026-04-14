using Microsoft.AspNetCore.Mvc;

namespace HobbySite.Controllers;

/// <summary>Serves the tutoring cost calculator view (Mission 5 second view).</summary>
public class CalculatorController : Controller
{
    private const decimal HourlyTutoringRate = 45.00m;

    /// <summary>Calculator page; hourly rate is passed to the view for display.</summary>
    public IActionResult Index()
    {
        ViewBag.HourlyRate = HourlyTutoringRate;
        return View();
    }
}
