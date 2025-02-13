using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities.TodoItem;

public class CommentEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment cannot be empty.")]
    public string? Comment { get; set; }

    [Required]
    [ForeignKey("User")]
    public string? UserId { get; set; }

    [Required]
    [ForeignKey("TodoItem")]
    public int TodoItemId { get; set; }

    public UserEntity? User { get; set; }

    public TodoItemEntity? TodoItem { get; set; }
}
