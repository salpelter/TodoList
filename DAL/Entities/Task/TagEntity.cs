using System.ComponentModel.DataAnnotations;

namespace DAL.Entities.Task;

public class TagEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tag name is required.")]
    public string? Name { get; set; }

    // navigation property
    public ICollection<TaskEntity>? Tasks { get; private set; } = new List<TaskEntity>();
}
