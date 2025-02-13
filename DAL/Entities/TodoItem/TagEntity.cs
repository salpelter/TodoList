using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities.TodoItem;

public class TagEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tag name is required.")]
    public string? Name { get; set; }

    // navigation property
    public ICollection<TodoItemEntity>? Tasks { get; }

    // TODO: probably need a user here as well
}
