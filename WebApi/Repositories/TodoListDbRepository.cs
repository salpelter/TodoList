using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Entities;

namespace WebApi.Repositories;
#pragma warning disable S125 // Sections of code should not be commented out

// no logic or validation here, just interaction with the db
public class TodoListDbRepository : ITodoListDbRepository
{
    private readonly TodoListDbContext dbContext;

    public TodoListDbRepository(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<ICollection<TodoListEntity>> GetAllAsync()
    {
        // The most common and appropriate use case for AsNoTracking() is
        // when you're retrieving data for display or read-only purposes.
        // If you're not planning to modify the entities and save them
        // back to the database, tracking them is unnecessary overhead.
        var todoLists = await this.dbContext.TodoLists
            .AsNoTracking()
            .Include(x => x.Tasks)
            .ToListAsync();

        return todoLists; // retuns an empty collection if there are no entries in the TodoListsDB
    }

    public async Task<TodoListEntity?> GetByIdAsync(int id)
    {
        var todoList = await this.dbContext.TodoLists
            .AsNoTracking()
            .Include(tl => tl.Tasks)
            .FirstOrDefaultAsync(tl => tl.Id == id); // since TodoListEntity is a reference type, default value is gonna be null

        return todoList;
    }

    public async Task<TodoListEntity> AddAsync(TodoListEntity todoListDto)
    {
        _ = await this.dbContext.TodoLists.AddAsync(todoListDto);
        _ = await this.dbContext.SaveChangesAsync();

        return todoListDto;
    }

    public async Task<TodoListEntity?> UpdateAsync(int id, TodoListEntity todoListDto)
    {
        ArgumentNullException.ThrowIfNull(todoListDto);

        // Could use this instead:
        // var entity = await this.dbContext.TodoLists
        //    .Where(tl => tl.Id == id)
        //    .FirstOrDefaultAsync();
        var todoListToUpdate = await this.dbContext.TodoLists.FindAsync(id);

        if (todoListToUpdate is null)
        {
            return null;
        }

        todoListToUpdate.Title = todoListDto.Title;
        todoListToUpdate.Description = todoListDto.Description;

        _ = await this.dbContext.SaveChangesAsync();

        return todoListToUpdate; // return updated to-do list
    }

    public async Task<bool> DeleteAsync(int id)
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
#pragma warning restore S125 // Sections of code should not be commented out
