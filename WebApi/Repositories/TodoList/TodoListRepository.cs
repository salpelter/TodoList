using DAL.Context;
using DAL.Entities.TodoList;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Repositories.TodoList;

// no logic or validation here, just interaction with the db
public class TodoListRepository : ITodoListRepository
{
    private readonly TodoListDbContext dbContext;

    public TodoListRepository(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<ICollection<TodoListEntity>> GetAllTodoListsAsync()
    {
        // The most common and appropriate use case for AsNoTracking() is
        // when you're retrieving data for display or read-only purposes.
        // If you're not planning to modify the entities and save them
        // back to the database, tracking them is unnecessary overhead.
        var todoLists = await this.dbContext.TodoLists
            .AsNoTracking()
            .Include(tl => tl.Tasks)
            .ToListAsync();

        return todoLists; // retuns an empty collection if there are no entries in the TodoListsDB
    }

    public async Task<TodoListEntity?> GetTodoListByIdAsync(int id)
    {
        var todoList = await this.dbContext.TodoLists
            .AsNoTracking()
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == id); // since TodoListEntity is a reference type, default value is gonna be null

        return todoList;
    }

    public async Task<TodoListEntity> AddTodoListAsync(TodoListEntity todoListEntity)
    {
        _ = await this.dbContext.TodoLists.AddAsync(todoListEntity);
        _ = await this.dbContext.SaveChangesAsync();

        return todoListEntity;
    }

    public async Task<TodoListEntity?> UpdateTodoListAsync(int id, TodoListEntity todoListEntity)
    {
        // Could use this instead:
        // var entity = await this.dbContext.TodoLists
        //    .Where(tl => tl.Id == id)
        //    .FirstOrDefaultAsync();
        var todoListToUpdate = await this.dbContext.TodoLists.FindAsync(id);

        if (todoListToUpdate is null || todoListEntity is null)
        {
            return null;
        }

        todoListToUpdate.Title = todoListEntity.Title;
        todoListToUpdate.Description = todoListEntity.Description;

        _ = await this.dbContext.SaveChangesAsync();

        return todoListToUpdate; // return updated to-do list
    }

    public async Task<bool> DeleteTodoListAsync(int id)
    {
        var todoListToDelete = await this.dbContext.TodoLists.FindAsync(id);

        if (todoListToDelete is null)
        {
            return false; // not found
        }

        // EF Core uses the type of the newTodoList entity to determine
        // which DbSet to use.  It looks at the DbContext and finds the
        // DbSet property whose generic type matches the type of newTodoList.
        _ = this.dbContext.TodoLists.Remove(todoListToDelete);
        _ = await this.dbContext.SaveChangesAsync();
        return true;
    }
}
