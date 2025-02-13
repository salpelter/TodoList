using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities.TodoItem;

public class TodoItemEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Required(ErrorMessage = "Creation date is required.")]
    public DateTime CreatedDate { get; set; }

    // makes sense to be nullable
    public DateTime? DueDate { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    public TaskStatus Status { get; set; }

    [Required]
    [ForeignKey("TodoList")] // refers to the navigation property name below
    public int TodoListId { get; set; }

    [ForeignKey("Tag")]
    public int TagId { get; set; }

    // navigation properties
    public TodoListEntity? TodoList { get; set; }

    public ICollection<TagEntity>? Tag { get; }

    public ICollection<CommentEntity>? Comments { get; }
}
