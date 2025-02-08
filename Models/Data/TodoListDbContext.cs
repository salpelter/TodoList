using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace Models.Data;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    public DbSet<TodoItemEntity> TodoItems => this.Set<TodoItemEntity>();
}
