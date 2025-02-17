using DAL.Entities.TodoList;

namespace WebApi.Repositories.TodoList;

public interface ITodoListRepository
{
    Task<ICollection<TodoListEntity>> GetAllTodoListsAsync();

    Task<TodoListEntity?> GetTodoListByIdAsync(int id);

    Task<TodoListEntity> AddTodoListAsync(TodoListEntity todoListEntity);

    Task<TodoListEntity?> UpdateTodoListAsync(int id, TodoListEntity todoListEntity);

    Task<bool> DeleteTodoListAsync(int id);
}
