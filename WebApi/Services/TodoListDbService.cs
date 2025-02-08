using WebApi.DTOs;
using WebApi.Mappings;
using WebApi.Repositories;

namespace WebApi.Services;

public class TodoListDbService : ITodoListDbService
{
    private readonly ITodoListDbRepository dbRepository;

    public TodoListDbService(ITodoListDbRepository dbRepository)
    {
        this.dbRepository = dbRepository;
    }

    public async Task<ICollection<TodoListDto>> GetAllTodoListsAsync()
    {
        var todoLists = await this.dbRepository.GetAllAsync();

        // projecting entities into DTOs for the user
        var todoListsDto = todoLists.Select(tl => TodoListMapper.ToDto(tl));

        return todoListsDto.ToList();
    }

    public async Task<TodoListDto?> GetTodoListByIdAsync(int id)
    {
        var todoList = await this.dbRepository.GetByIdAsync(id);

        if (todoList is null)
        {
            return null; // not found
        }

        var todoListDto = TodoListMapper.ToDto(todoList);

        return todoListDto;
    }

    public async Task<TodoListDto> AddTodoListAsync(TodoListDto todoListDto)
    {
        var newTodoList = await this.dbRepository.AddAsync(TodoListMapper.ToEntity(todoListDto));

        // reflect actual state of the entity
        var addedTodoListDto = TodoListMapper.ToDto(newTodoList);

        return addedTodoListDto;
    }

    public async Task<TodoListDto?> UpdateTodoListAsync(int id, TodoListDto todoListDto)
    {
        ArgumentNullException.ThrowIfNull(todoListDto);

        var todoListToUpdate = await this.dbRepository.UpdateAsync(id, TodoListMapper.ToEntity(todoListDto));

        if (todoListToUpdate is null)
        {
            return null; // not found
        }

        var updatedTodoListDto = TodoListMapper.ToDto(todoListToUpdate);

        return updatedTodoListDto;
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        return await this.dbRepository.DeleteAsync(id);
    }
}
