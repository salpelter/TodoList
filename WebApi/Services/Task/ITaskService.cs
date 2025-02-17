using DAL.DataModels.Task;

namespace WebApi.Services.Task;

public interface ITaskService
{
    Task<ICollection<TaskServiceModel>> GetAllTasksByTodoListIdAsync(int todoListId);

    Task<TaskServiceModel?> GetTaskByIdAsync(int todoListId, int taskId);

    Task<TaskServiceModel?> AddTaskAsync(int todoListId, TaskServiceModel taskServiceModel);

    Task<TaskServiceModel?> UpdateTaskAsync(int todoListId, int taskId, TaskServiceModel taskServiceModel);

    Task<bool> DeleteTaskAsync(int todoListId, int taskId);
}
