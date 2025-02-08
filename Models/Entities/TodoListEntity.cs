using System.ComponentModel.DataAnnotations;

namespace Models.Entities;

public class TodoListEntity
{
    public int Id { get; set; }

    [Required]
    public string? Title { get; set; }

    public string? Description { get; set; }

    // Navigation property
    public ICollection<TodoItemEntity>? Tasks { get; }
}
