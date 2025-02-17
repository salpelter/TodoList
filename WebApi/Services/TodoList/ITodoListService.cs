using DAL.DataModels.TodoList;

namespace WebApi.Services.TodoList;

public interface ITodoListService
{
    // CRUD operations
    Task<ICollection<TodoListServiceModel>> GetAllTodoListsAsync();

    Task<TodoListServiceModel?> GetTodoListByIdAsync(int id);

    Task<TodoListServiceModel> AddTodoListAsync(TodoListServiceModel todoListServiceModel);

    Task<TodoListServiceModel?> UpdateTodoListAsync(int id, TodoListServiceModel todoListServiceModel);

    Task<bool> DeleteTodoListAsync(int id);
}
