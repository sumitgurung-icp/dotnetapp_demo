

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mypro.Models;

namespace mypro.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Employee());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View(employee);
        }

        // UI-only placeholder: Oracle 11g insert will go here in the next step
        TempData["Message"] = $"UI received employee: {employee.FirstName} {employee.LastName} ({employee.JobId})";
        return RedirectToAction(nameof(Create));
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
