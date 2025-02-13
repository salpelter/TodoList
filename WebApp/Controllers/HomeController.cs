using Microsoft.AspNetCore.Mvc;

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
