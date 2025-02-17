using System.Threading.Tasks;
using DAL.DataModels.Task;
using DAL.DataModels.TodoList;
using DAL.Entities.Task;
using DAL.Entities.TodoList;
using WebApi.Repositories.Task;

namespace WebApi.Services.Task;

public class TaskService : ITaskService
{
    private readonly ITaskRepository dbRepository;

    public TaskService(ITaskRepository dbRepository)
    {
        this.dbRepository = dbRepository;
    }

    public async Task<ICollection<TaskServiceModel>> GetAllTasksByTodoListIdAsync(int todoListId)
    {
        var tasks = await this.dbRepository.GetAllTasksByTodoListIdAsync(todoListId);

        var tasksServiceModels = tasks.Select(tl => TaskServiceModel.ToServiceModel(tl));

        return tasksServiceModels.ToList();
    }

    public async Task<TaskServiceModel?> GetTaskByIdAsync(int todoListId, int taskId)
    {
        var task = await this.dbRepository.GetTaskByIdAsync(todoListId, taskId);

        if (task is null)
        {
            return null; // not found
        }

        return TaskServiceModel.ToServiceModel(task);
    }

    public async Task<TaskServiceModel?> AddTaskAsync(int todoListId, TaskServiceModel taskServiceModel)
    {
        ArgumentNullException.ThrowIfNull(taskServiceModel);

        var newTask = await this.dbRepository.AddTaskAsync(todoListId, TaskEntity.ToEntity(taskServiceModel));

        if (newTask is null)
        {
            return null; // return not found in the controller
        }

        var addedTaskServiceModel = TaskServiceModel.ToServiceModel(newTask);

        return addedTaskServiceModel;
    }

    public async Task<TaskServiceModel?> UpdateTaskAsync(int todoListId, int taskId, TaskServiceModel taskServiceModel)
    {
        ArgumentNullException.ThrowIfNull(taskServiceModel);

        var taskToUpdate = await this.dbRepository.GetTaskByIdAsync(todoListId, taskId);

        if (taskToUpdate is null)
        {
            return null; // return not found in the controller
        }

        if (taskToUpdate.TodoList is null)
        {
            throw new InvalidOperationException("TodoList can't be null");
        }

        taskServiceModel.TodoListId = taskToUpdate.TodoListId;
        taskServiceModel.TodoList = TodoListServiceModel.ToServiceModel(taskToUpdate.TodoList);

        var updatedTask = await this.dbRepository.UpdateTaskAsync(todoListId, taskId, TaskEntity.ToEntity(taskServiceModel));

        if (updatedTask is null)
        {
            return null; // not found
        }

        var updatedTaskServiceModel = TaskServiceModel.ToServiceModel(updatedTask);

        return updatedTaskServiceModel;
    }

    public async Task<bool> DeleteTaskAsync(int todoListId, int taskId)
    {
        var taskToDelete = await this.dbRepository.GetTaskByIdAsync(todoListId, taskId);

        if (taskToDelete is null)
        {
            return false; // return not found in the controller
        }

        var isDeleted = await this.dbRepository.DeleteTaskAsync(todoListId, taskId);
        return isDeleted;
    }
}
