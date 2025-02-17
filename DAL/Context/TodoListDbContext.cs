using DAL.Entities.Task;
using DAL.Entities.TodoList;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    public DbSet<TaskEntity> Tasks => this.Set<TaskEntity>();

    public DbSet<TagEntity> Tags => this.Set<TagEntity>();

    public DbSet<CommentEntity> Comments => this.Set<CommentEntity>();
}
