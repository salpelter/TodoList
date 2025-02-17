using DAL.Context;
using DAL.Entities.Task;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Repositories.Task;

public class TaskRepository : ITaskRepository
{
    private readonly TodoListDbContext dbContext;

    public TaskRepository(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // i just realized i'm probably not gonna need this function
    /*public async Task<ICollection<TaskEntity>> GetAllTasksAsync()
    {
        var tasks = await this.dbContext.Tasks
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .ToListAsync();

        return tasks;
    }*/

    public async Task<TaskEntity?> GetTaskByIdAsync(int todoListId, int taskId)
    {
        var todoList = await this.dbContext.TodoLists
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == todoListId);

        if (todoList is null)
        {
            return null;
        }

        var task = await this.dbContext.Tasks
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => (t.Id == taskId) && (t.TodoListId == todoList.Id));

        return task;
    }

    public async Task<ICollection<TaskEntity>> GetAllTasksByTodoListIdAsync(int todoListId)
    {
        var todoList = await this.dbContext.TodoLists
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == todoListId);

        if (todoList is null)
        {
            throw new ArgumentNullException(nameof(todoListId), "Todo list with the given ID was not found.");
        }

        var tasks = await this.dbContext.Tasks
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .Where(t => t.TodoListId == todoListId)
            .ToListAsync();

        return tasks;
    }

    public async Task<TaskEntity?> AddTaskAsync(int todoListId, TaskEntity taskEntity)
    {
        ArgumentNullException.ThrowIfNull(taskEntity);

        var todoList = await this.dbContext.TodoLists
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => todoListId == tl.Id);

        if (todoList is null)
        {
            return null; // return not found in the controller
        }

        taskEntity.CreatedDate = DateTime.Now;
        taskEntity.Status = 0;
        taskEntity.TodoListId = todoListId;
        taskEntity.TodoList = todoList;

        _ = await this.dbContext.Tasks.AddAsync(taskEntity);
        _ = await this.dbContext.SaveChangesAsync();

        return taskEntity;
    }

    public async Task<TaskEntity?> UpdateTaskAsync(int todoListId, int taskId, TaskEntity taskEntity)
    {
        ArgumentNullException.ThrowIfNull(taskEntity);

        var todoList = await this.dbContext.TodoLists
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == todoListId);

        if (todoList is null)
        {
            return null;
        }

        var task = await this.dbContext.Tasks
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => (t.Id == taskId) && (t.TodoListId == todoList.Id));

        if (task is null)
        {
            return null; // return not found in the controller
        }

        task.Title = taskEntity.Title;
        task.Description = taskEntity.Description;
        task.Status = taskEntity.Status;
        task.DueDate = taskEntity.DueDate;
        task.TodoListId = taskEntity.TodoListId;

        // i'm not 100% sure why, but this caused an exception
        // task.TodoList = taskEntity.TodoList;

        _ = await this.dbContext.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteTaskAsync(int todoListId, int taskId)
    {
        var todoList = await this.dbContext.TodoLists
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == todoListId);

        if (todoList is null)
        {
            return false;
        }

        var task = await this.dbContext.Tasks
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => (t.Id == taskId) && (t.TodoListId == todoList.Id));

        if (task is null)
        {
            return false; // return not found in the controller
        }

        _ = this.dbContext.Tasks.Remove(task);
        _ = await this.dbContext.SaveChangesAsync();
        return true;
    }
}
