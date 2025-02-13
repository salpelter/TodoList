using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[Route("welcome")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return this.View();
        // return RedirectToAction("Index", "TodoList");
    }
}
