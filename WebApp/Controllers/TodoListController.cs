using DAL.DataModels;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;
using WebApp.ViewModels;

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
        var viewModel = await this.todoListApiService.GetAllTodoListsAsync();

        return this.View(viewModel);
    }

    [HttpGet]
    [Route("create")]
    public async Task<IActionResult> Create()
    {
        return this.View();
    }

    [HttpPost]
    [Route("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoListCreateDto createDto)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(TodoListViewModel.ToViewModel(createDto));
        }

        var viewModel = await this.todoListApiService.AddTodoListAsync(createDto);

        if (viewModel is not null)
        {
            this.TempData["SuccessMessage"] = "Todo list created successfully.";
            return this.RedirectToAction("Index");
        }

        this.ModelState.AddModelError(string.Empty, "Failed to create a todo list.");
        return this.View(createDto);
    }
}
