using DAL.DataModels.Task;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services.Task;

namespace WebApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly ITaskService taskService;

    public TaskController(ITaskService taskService)
    {
        this.taskService = taskService;
    }

    [HttpGet("{todoListId}")]
    public async Task<IActionResult> GetAll(int todoListId)
    {
        if (todoListId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(todoListId));
        }

        var tasks = await this.taskService.GetAllTasksByTodoListIdAsync(todoListId);

        return this.Ok(tasks.Select(t => TaskGetDto.ToGetDto(t)));
    }

    [HttpGet("{todoListId}/{taskId}")]
    public async Task<IActionResult> GetById(int todoListId, int taskId)
    {
        if (todoListId < 0 || taskId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(todoListId));
        }

        var task = await this.taskService.GetTaskByIdAsync(todoListId, taskId);

        if (task is null)
        {
            return this.NotFound();
        }

        return this.Ok(TaskGetDto.ToGetDto(task));
    }

    [HttpPost("{todoListId}")]
    public async Task<IActionResult> AddTask(int todoListId, [FromBody] TaskCreateDto createDto)
    {
        if (todoListId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(todoListId));
        }

        var serviceModel = TaskServiceModel.ToServiceModel(createDto);
        var task = await this.taskService.AddTaskAsync(todoListId, serviceModel);

        if (task is null)
        {
            return this.NotFound();
        }

        var getDto = TaskGetDto.ToGetDto(task);

        return this.CreatedAtAction(nameof(this.GetById), new { todoListId = task.TodoListId, taskId = task.Id }, getDto);
    }

    [HttpPut("{todoListId}/{taskId}")]
    public async Task<IActionResult> UpdateTask(int todoListId, int taskId, [FromBody] TaskUpdateDto updateDto)
    {
        if (todoListId < 0 || taskId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(todoListId));
        }

        var task = await this.taskService.UpdateTaskAsync(todoListId, taskId, TaskServiceModel.ToServiceModel(updateDto));

        if (task is null)
        {
            return this.NotFound();
        }

        return this.Ok(TaskUpdateDto.ToUpdateDto(task));
    }

    [HttpDelete("{todoListId}/{taskId}")]
    public async Task<IActionResult> DeleteTask(int todoListId, int taskId)
    {
        if (todoListId < 0 || taskId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(todoListId));
        }

        var task = await this.taskService.DeleteTaskAsync(todoListId, taskId);

        if (!task)
        {
            return this.NotFound();
        }

        return this.NoContent();
    }
}
