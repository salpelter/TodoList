using DAL.Entities;
using DAL.Entities.TodoItem;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    public DbSet<TodoItemEntity> TodoItems => this.Set<TodoItemEntity>();

    public DbSet<TagEntity> Tags => this.Set<TagEntity>();

    public DbSet<CommentEntity> Comments => this.Set<CommentEntity>();
}
