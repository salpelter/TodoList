using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities.Task;

public class CommentEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment cannot be empty.")]
    public string? Comment { get; set; }

    [Required]
    [ForeignKey("Task")]
    public int TaskId { get; set; }

    public TaskEntity? Task { get; set; }
}
