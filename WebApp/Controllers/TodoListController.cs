using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers;

[Route("todo-lists")]
public class TodoListController : Controller
{
    private readonly ITodoListApiService todoListApiService;

    public TodoListController(ITodoListApiService todoListApiService)
    {
        this.todoListApiService = todoListApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var responseModel = await todoListApiService.GetAllTodoListsAsync();

        return View(responseModel);
    }

    [HttpGet]
    [Route("create")]
    public async Task<IActionResult> Create()
    {
        return View();
    }

    /*
    [HttpPost]
    [Route("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create()
    {

    }
    */
}
