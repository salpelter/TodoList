using WebApp.ViewModels;

namespace WebApp.Services;

public interface ITodoListApiService
{
    Task<ICollection<TodoListViewModel>?> GetAllTodoListsAsync();

    Task<TodoListViewModel?> GetTodoListByIdAsync(int id);

    Task<TodoListViewModel> AddTodoListAsync(TodoListViewModel todoListDto);

    Task<TodoListViewModel?> UpdateTodoListAsync(int id, TodoListViewModel todoListDto);

    Task<bool> DeleteTodoListAsync(int id);
}
