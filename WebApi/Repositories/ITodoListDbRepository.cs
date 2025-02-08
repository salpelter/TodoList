using Models.Entities;

namespace WebApi.Repositories;

public interface ITodoListDbRepository
{
    Task<ICollection<TodoListEntity>> GetAllAsync();

    Task<TodoListEntity?> GetByIdAsync(int id);

    Task<TodoListEntity> AddAsync(TodoListEntity todoListDto);

    Task<TodoListEntity?> UpdateAsync(int id, TodoListEntity todoListDto);

    Task<bool> DeleteAsync(int id);
}
