using DAL.DataModels;
using DAL.Entities;
using WebApi.Repositories;

namespace WebApi.Services;

public class TodoListDbService : ITodoListDbService
{
    private readonly ITodoListDbRepository dbRepository;

    public TodoListDbService(ITodoListDbRepository dbRepository)
    {
        this.dbRepository = dbRepository;
    }

    public async Task<ICollection<TodoListServiceModel>> GetAllTodoListsAsync()
    {
        var todoLists = await this.dbRepository.GetAllAsync();

        // projecting entities into DTOs for the user
        var todoListsDto = todoLists.Select(tl => TodoListServiceModel.ToServiceModel(tl));

        return todoListsDto.ToList();
    }

    public async Task<TodoListServiceModel?> GetTodoListByIdAsync(int id)
    {
        var todoList = await this.dbRepository.GetByIdAsync(id);

        if (todoList is null)
        {
            return null; // not found
        }

        var todoListDto = TodoListServiceModel.ToServiceModel(todoList);

        return todoListDto;
    }

    public async Task<TodoListServiceModel> AddTodoListAsync(TodoListServiceModel todoListDto)
    {
        var newTodoList = await this.dbRepository.AddAsync(TodoListEntity.ToEntity(todoListDto));

        // reflect the actual state of the entity
        var addedTodoListDto = TodoListServiceModel.ToServiceModel(newTodoList);

        return addedTodoListDto;
    }

    public async Task<TodoListServiceModel?> UpdateTodoListAsync(int id, TodoListServiceModel todoListDto)
    {
        ArgumentNullException.ThrowIfNull(todoListDto);

        var todoListToUpdate = await this.dbRepository.UpdateAsync(id, TodoListEntity.ToEntity(todoListDto));

        if (todoListToUpdate is null)
        {
            return null; // not found
        }

        var updatedTodoListDto = TodoListServiceModel.ToServiceModel(todoListToUpdate);

        return updatedTodoListDto;
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        return await this.dbRepository.DeleteAsync(id);
    }
}
