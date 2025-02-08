using WebApi.DTOs;

namespace WebApi.Services;

public interface ITodoListDbService
{
    // CRUD operations
    Task<ICollection<TodoListDto>> GetAllTodoListsAsync();

    Task<TodoListDto?> GetTodoListByIdAsync(int id);

    Task<TodoListDto> AddTodoListAsync(TodoListDto todoListDto);

    Task<TodoListDto?> UpdateTodoListAsync(int id, TodoListDto todoListDto);

    Task<bool> DeleteTodoListAsync(int id);
}
