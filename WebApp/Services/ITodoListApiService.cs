using DAL.DataModels;
using WebApp.ViewModels;

namespace WebApp.Services;

public interface ITodoListApiService
{
    Task<TodoListsViewModel> GetAllTodoListsAsync(int page = 1);

    Task<TodoListGetDto> GetTodoListByIdAsync(int id);

    Task<TodoListCreateDto> AddTodoListAsync(TodoListCreateDto createDto);

    Task<TodoListUpdateDto> UpdateTodoListAsync(int id, TodoListUpdateDto updateDto);

    Task<bool> DeleteTodoListAsync(int id);
}
