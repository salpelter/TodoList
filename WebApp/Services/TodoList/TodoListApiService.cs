using System.Text.Json;
using DAL.DataModels.TodoList.Dtos;
using WebApp.ViewModels;

namespace WebApp.Services.TodoList;

public class TodoListApiService : ITodoListApiService
{
    private readonly HttpClient httpClient;

    private readonly string baseUrl;

    private readonly int itemsPerPage = 8;

    private readonly JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions()
    {
        PropertyNameCaseInsensitive = true,
    };

    public TodoListApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.baseUrl = "https://localhost:7118/api/todo-lists";
    }

    public async Task<TodoListsViewModel> GetAllTodoListsAsync(int page = 1)
    {
        var uri = new Uri(this.baseUrl);
        var response = await this.httpClient.GetAsync(uri);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to fetch data. Status code: {response.StatusCode}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrEmpty(responseContent))
        {
            throw new InvalidOperationException("Received an empty/null response from the server.");
        }

        var responseGetDto = JsonSerializer.Deserialize<ICollection<TodoListGetDto>>(responseContent, this.jsonSerializerOptions);

        if (responseGetDto is null)
        {
            return new TodoListsViewModel();
        }

        var todoListsViewModel = new TodoListsViewModel
        {
            TodoLists = responseGetDto
                .Skip((page - 1) * this.itemsPerPage)
                .Take(this.itemsPerPage)
                .ToList(),

            PagingInfo = new PagingInfo
            {
                TotalItems = responseGetDto.Count,
                CurrentPage = page,
                ItemsPerPage = this.itemsPerPage,
            },
        };

        return todoListsViewModel;
    }

    public async Task<TodoListGetDto> GetTodoListByIdAsync(int id)
    {
        var uri = new Uri($"{this.baseUrl}/{id}");
        var response = await this.httpClient.GetAsync(uri);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to update data. Status code: {response.StatusCode}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrEmpty(responseContent))
        {
            throw new InvalidOperationException("Received an empty/null response from the server.");
        }

        var responseGetDto = JsonSerializer.Deserialize<TodoListGetDto>(responseContent, this.jsonSerializerOptions);

        if (responseGetDto is null)
        {
            throw new HttpRequestException($"Failed to fetch data. Status code: {response.StatusCode}");
        }

        return responseGetDto;
    }

    public async Task<TodoListCreateDto> AddTodoListAsync(TodoListCreateDto createDto)
    {
        var uri = new Uri(this.baseUrl);

        /* variant 1

        var json = JsonSerializer.Serialize(createDto);
        using var content = new StringContent(json, Encoding.UTF8, "application/json"); // StringContent is a drived class of HttpContent

        var response = await httpClient.PostAsync(uri, content);*/

        // variant 2

        using var content = JsonContent.Create(createDto);
        var response = await this.httpClient.PostAsync(uri, content);

        // variant 3 - even better (?)
        // var response = await this.httpClient.PostAsJsonAsync(uri, createDto);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to add data. Status code: {response.StatusCode}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrEmpty(responseContent))
        {
            throw new InvalidOperationException("Received an empty/null response from the server.");
        }

        var responseCreateDto = JsonSerializer.Deserialize<TodoListCreateDto>(responseContent, this.jsonSerializerOptions)
            ?? throw new InvalidOperationException("Failed to deserialize the response content.");

        return responseCreateDto;
    }

    public async Task<TodoListUpdateDto> UpdateTodoListAsync(int id, TodoListUpdateDto updateDto)
    {
        var uri = new Uri($"{this.baseUrl}/{id}");
        var response = await this.httpClient.PutAsJsonAsync(uri, updateDto);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to update data. Status code: {response.StatusCode}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrEmpty(responseContent))
        {
            throw new InvalidOperationException("Received an empty/null response from the server.");
        }

        var responseUpdateDto = JsonSerializer.Deserialize<TodoListUpdateDto>(responseContent, this.jsonSerializerOptions)
            ?? throw new InvalidOperationException("Failed to deserialize the response content.");

        return responseUpdateDto;
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        var uri = new Uri($"{this.baseUrl}/{id}");
        var response = await this.httpClient.DeleteAsync(uri);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to update data. Status code: {response.StatusCode}");
        }

        return true;
    }
}
