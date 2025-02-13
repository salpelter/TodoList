using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DAL.DataModels;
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
        var uri = new Uri(this.baseUrl);
        var response = await this.httpClient.GetAsync(uri);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var todoLists = JsonSerializer.Deserialize<ICollection<TodoListGetDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });

            if (todoLists is null)
            {
                return new List<TodoListViewModel>();
            }

            var todoListsViewModel = todoLists.Select(tl => TodoListViewModel.ToViewModel(tl));

            return todoListsViewModel.ToList();
        }

        throw new HttpRequestException($"Failed to fetch data. Status code: {response.StatusCode}");
    }

    public Task<TodoListViewModel?> GetTodoListByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<TodoListViewModel> AddTodoListAsync(TodoListCreateDto todoListDto)
    {
        var uri = new Uri(this.baseUrl);

        /* variant 1

        var json = JsonSerializer.Serialize(todoListDto);
        using var content = new StringContent(json, Encoding.UTF8, "application/json"); // StringContent is a drived class of HttpContent

        var response = await httpClient.PostAsync(uri, content);*/

        // variant 2

        using JsonContent content = JsonContent.Create(todoListDto);
        var response = await httpClient.PostAsync(uri, content);

        // even better
        // var response = await this.httpClient.PostAsJsonAsync(uri, todoListDto);

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var todoListViewModel = JsonSerializer.Deserialize<TodoListViewModel>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });

            return todoListViewModel ?? new TodoListViewModel();
        }

        throw new HttpRequestException($"Failed to add data. Status code: {response.StatusCode}");
    }

    public async Task<TodoListViewModel?> UpdateTodoListAsync(int id, TodoListUpdateDto todoListDto)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        throw new NotImplementedException();
    }
}
