using DAL.DataModels.TodoList.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services.TodoList;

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
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 0)
        {
            throw new ArgumentException("Argument can't be null", nameof(page));
        }

        var paginatedViewModel = await this.todoListApiService.GetAllTodoListsAsync(page);

        if (paginatedViewModel is null)
        {
            this.ModelState.AddModelError(string.Empty, "Failed to retrieve data.");
            return this.View();
        }

        return this.View(paginatedViewModel);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todoList = await this.todoListApiService.GetTodoListByIdAsync(id);

        if (todoList is null)
        {
            this.ModelState.AddModelError(string.Empty, "Failed to retrieve data.");
            return this.RedirectToAction("Index");
        }

        this.ViewData["TodoListTitle"] = todoList.Title;
        return this.View("Open", todoList);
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
            return this.View(createDto); // TODO: handle
        }

        var responseCreateDto = await this.todoListApiService.AddTodoListAsync(createDto);

        if (responseCreateDto is not null)
        {
            this.TempData["SuccessMessage"] = "Todo list created successfully.";
            return this.RedirectToAction("Index");
        }

        this.ModelState.AddModelError(string.Empty, "Failed to create a todo list.");
        return this.View(createDto);
    }

    [HttpGet]
    [Route("edit/{id}")]
    public async Task<IActionResult> Update(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction("Index");
        }

        var getDto = await this.todoListApiService.GetTodoListByIdAsync(id);

        if (getDto is null)
        {
            this.ModelState.AddModelError(string.Empty, "Failed to fetch data.");
            return this.View();
        }

        var updateDto = TodoListUpdateDto.ToUpdateDto(getDto);
        return this.View(updateDto);
    }

    [HttpPost]
    [Route("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, TodoListUpdateDto updateDto)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Argument can't be null", nameof(id));
        }

        if (!this.ModelState.IsValid)
        {
            return this.View(updateDto); // TODO: handle
        }

        var responseUpdateDto = await this.todoListApiService.UpdateTodoListAsync(id, updateDto);

        if (responseUpdateDto is not null)
        {
            this.TempData["SuccessMessage"] = "Todo list updated successfully.";
            return this.RedirectToAction("Index");
        }

        this.ModelState.AddModelError(string.Empty, "Failed to update the todo list.");
        return this.View(updateDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Argument can't be null", nameof(id));
        }

        if (!this.ModelState.IsValid)
        {
            return this.View(); // TODO: handle
        }

        var response = await this.todoListApiService.DeleteTodoListAsync(id);

        if (response)
        {
            this.TempData["SuccessMessage"] = "Todo list removed successfully.";
            return this.RedirectToAction("Index");
        }

        this.ModelState.AddModelError(string.Empty, "Failed to remove the todo list.");
        return this.View();
    }
}
