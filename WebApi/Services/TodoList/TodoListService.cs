using DAL.DataModels.TodoList;
using DAL.Entities.TodoList;
using WebApi.Repositories.TodoList;

namespace WebApi.Services.TodoList;

public class TodoListService : ITodoListService
{
    private readonly ITodoListRepository dbRepository;

    public TodoListService(ITodoListRepository dbRepository)
    {
        this.dbRepository = dbRepository;
    }

    public async Task<ICollection<TodoListServiceModel>> GetAllTodoListsAsync()
    {
        var todoLists = await this.dbRepository.GetAllTodoListsAsync();

        // projecting
        var todoListsServiceModel = todoLists.Select(tl => TodoListServiceModel.ToServiceModel(tl));

        return todoListsServiceModel.ToList();
    }

    public async Task<TodoListServiceModel?> GetTodoListByIdAsync(int id)
    {
        var todoList = await this.dbRepository.GetTodoListByIdAsync(id);

        if (todoList is null)
        {
            return null; // not found
        }

        var todoListServiceModel = TodoListServiceModel.ToServiceModel(todoList);

        return todoListServiceModel;
    }

    public async Task<TodoListServiceModel> AddTodoListAsync(TodoListServiceModel todoListServiceModel)
    {
        ArgumentNullException.ThrowIfNull(todoListServiceModel);

        var newTodoList = await this.dbRepository.AddTodoListAsync(TodoListEntity.ToEntity(todoListServiceModel));

        // reflect the actual state of the entity
        var addedTodoListServiceModel = TodoListServiceModel.ToServiceModel(newTodoList);

        return addedTodoListServiceModel;
    }

    public async Task<TodoListServiceModel?> UpdateTodoListAsync(int id, TodoListServiceModel todoListServiceModel)
    {
        ArgumentNullException.ThrowIfNull(todoListServiceModel);

        var todoListToUpdate = await this.dbRepository.UpdateTodoListAsync(id, TodoListEntity.ToEntity(todoListServiceModel));

        if (todoListToUpdate is null)
        {
            return null; // not found
        }

        var updatedTodoListServiceModel = TodoListServiceModel.ToServiceModel(todoListToUpdate);

        return updatedTodoListServiceModel;
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        return await this.dbRepository.DeleteTodoListAsync(id);
    }
}
