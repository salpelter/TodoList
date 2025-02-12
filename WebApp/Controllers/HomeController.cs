using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers;

[Route("welcome")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
        // return RedirectToAction("Index", "TodoList");
    }
}
