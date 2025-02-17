using DAL.DataModels.TodoList;
using DAL.DataModels.TodoList.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services.TodoList;

namespace WebApi.Controllers;

// TODO: exception handling
[ApiController]
[Route("api/todo-list")]
public class TodoListController : ControllerBase
{
    private readonly ITodoListService todoListService;

    public TodoListController(ITodoListService todoListService)
    {
        this.todoListService = todoListService; // constructor injection
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<TodoListGetDto>>> GetAll()
    {
        var todoLists = await this.todoListService.GetAllTodoListsAsync();

        return this.Ok(todoLists.Select(tl => TodoListGetDto.ToGetDto(tl)));
    }

    // Below, if you use [Route("{id}")] in combination, the route will still work,
    // but it’s redundant because [HttpGet("{id}")] already defines both the
    // HTTP method (GET) and the route pattern.

    // "parameter binding"
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoListGetDto>> GetTodoListById(int id)
    {
        if (id < 0)
        {
            throw new ArgumentNullException(nameof(id), "id can't be less than 0.");
        }

        var todoList = await this.todoListService.GetTodoListByIdAsync(id);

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

        var newTodoList = await this.todoListService.AddTodoListAsync(TodoListServiceModel.ToServiceModel(todoListDto));

        return this.CreatedAtAction(nameof(this.GetTodoListById), new { id = newTodoList.Id }, TodoListCreateDto.ToCreateDto(newTodoList));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoListUpdateDto>> UpdateTodoList(int id, [FromBody] TodoListUpdateDto todoListDto)
    {
        if (id < 0)
        {
            throw new ArgumentNullException(nameof(id), "id can't be less than 0.");
        }

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        var todoListToUpdate = await this.todoListService.UpdateTodoListAsync(id, TodoListServiceModel.ToServiceModel(todoListDto));

        if (todoListToUpdate is null)
        {
            return this.NotFound();
        }

        return this.Ok(TodoListUpdateDto.ToUpdateDto(todoListToUpdate));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoList(int id)
    {
        if (id < 0)
        {
            throw new ArgumentNullException(nameof(id), "id can't be less than 0.");
        }

        var isDeleted = await this.todoListService.DeleteTodoListAsync(id);

        if (!isDeleted)
        {
            return this.NotFound();
        }

        return this.NoContent();
    }
}
