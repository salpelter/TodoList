using DAL.DataModels;

namespace WebApi.Services;

public interface ITodoListDbService
{
    // CRUD operations
    Task<ICollection<TodoListServiceModel>> GetAllTodoListsAsync();

    Task<TodoListServiceModel?> GetTodoListByIdAsync(int id);

    Task<TodoListServiceModel> AddTodoListAsync(TodoListServiceModel todoListDto);

    Task<TodoListServiceModel?> UpdateTodoListAsync(int id, TodoListServiceModel todoListDto);

    Task<bool> DeleteTodoListAsync(int id);
}
