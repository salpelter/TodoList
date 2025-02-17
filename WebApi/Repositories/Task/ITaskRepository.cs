using DAL.Entities.Task;

namespace WebApi.Repositories.Task;

public interface ITaskRepository
{
    Task<ICollection<TaskEntity>> GetAllTasksByTodoListIdAsync(int todoListId);

    Task<TaskEntity?> GetTaskByIdAsync(int todoListId, int taskId);

    Task<TaskEntity?> AddTaskAsync(int todoListId, TaskEntity taskEntity);

    Task<TaskEntity?> UpdateTaskAsync(int todoListId, int taskId, TaskEntity taskEntity);

    Task<bool> DeleteTaskAsync(int todoListId, int taskId);
}
