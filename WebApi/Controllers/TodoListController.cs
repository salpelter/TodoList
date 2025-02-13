using DAL.DataModels;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers;

// TODO: exception handling
[ApiController]
[Route("api/todo-list")]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDbService dbService;

    public TodoListController(ITodoListDbService dbService)
    {
        this.dbService = dbService; // constructor injection
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<TodoListGetDto>>> GetAll()
    {
        var todoLists = await this.dbService.GetAllTodoListsAsync();

        return this.Ok(todoLists.Select(tl => TodoListGetDto.ToGetDto(tl)));
    }

    // Below, if you use [Route("{id}")] in combination, the route will still work,
    // but it’s redundant because [HttpGet("{id}")] already defines both the
    // HTTP method (GET) and the route pattern.

    // "parameter binding"
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoListGetDto>> GetTodoListById(int id)
    {
        var todoList = await this.dbService.GetTodoListByIdAsync(id);

        if (todoList is null)
        {
            return this.NotFound(); // not required to return a body
        }

        return this.Ok(TodoListGetDto.ToGetDto(todoList));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodoList([FromBody] TodoListCreateDto todoListDto)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        var newTodoList = await this.dbService.AddTodoListAsync(TodoListServiceModel.ToServiceModel(todoListDto));

        return this.CreatedAtAction(nameof(this.GetTodoListById), new { id = newTodoList.Id }, TodoListCreateDto.ToCreateDto(newTodoList));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoListUpdateDto>> UpdateTodoList(int id, [FromBody] TodoListUpdateDto todoListDto)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        var todoListToUpdate = await this.dbService.UpdateTodoListAsync(id, TodoListServiceModel.ToServiceModel(todoListDto));

        if (todoListToUpdate is null)
        {
            return this.NotFound();
        }

        return this.Ok(TodoListUpdateDto.ToUpdateDto(todoListToUpdate));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoList(int id)
    {
        var isDeleted = await this.dbService.DeleteTodoListAsync(id);

        if (!isDeleted)
        {
            return this.NotFound();
        }

        return this.NoContent();
    }
}
