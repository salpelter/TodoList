using System.Text.Json;
using WebApp.ViewModels;

namespace WebApp.Services;

public class TodoListApiService : ITodoListApiService
{
    private HttpClient httpClient;

    private string baseUrl;

    public TodoListApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.baseUrl = "https://localhost:7118/api/todo-list";
    }

    public async Task<ICollection<TodoListViewModel>?> GetAllTodoListsAsync()
    {
        var uri = new Uri(baseUrl);
        var response = await httpClient.GetAsync(uri);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var todoLists = JsonSerializer.Deserialize<ICollection<TodoListViewModel>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });

            return todoLists;
        }

        return null;
    }

    public Task<TodoListViewModel?> GetTodoListByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<TodoListViewModel> AddTodoListAsync(TodoListViewModel todoListDto)
    {
        throw new NotImplementedException();
    }

    public Task<TodoListViewModel?> UpdateTodoListAsync(int id, TodoListViewModel todoListDto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteTodoListAsync(int id)
    {
        throw new NotImplementedException();
    }
}
