using DAL.DataModels.TodoList.Dtos;
using WebApp.ViewModels;

namespace WebApp.Services.TodoList;

public interface ITodoListApiService
{
    Task<TodoListsViewModel> GetAllTodoListsAsync(int page = 1);

    Task<TodoListGetDto> GetTodoListByIdAsync(int id);

    Task<TodoListCreateDto> AddTodoListAsync(TodoListCreateDto createDto);

    Task<TodoListUpdateDto> UpdateTodoListAsync(int id, TodoListUpdateDto updateDto);

    Task<bool> DeleteTodoListAsync(int id);
}
