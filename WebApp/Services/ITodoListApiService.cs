using DAL.DataModels;
using WebApp.ViewModels;

namespace WebApp.Services;

public interface ITodoListApiService
{
    Task<ICollection<TodoListViewModel>?> GetAllTodoListsAsync();

    Task<TodoListViewModel?> GetTodoListByIdAsync(int id);

    Task<TodoListViewModel> AddTodoListAsync(TodoListCreateDto todoListDto);

    Task<TodoListViewModel?> UpdateTodoListAsync(int id, TodoListUpdateDto todoListDto);

    Task<bool> DeleteTodoListAsync(int id);
}
