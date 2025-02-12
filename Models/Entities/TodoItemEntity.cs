using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models.Entities;

public class TodoItemEntity
{
    public int Id { get; set; }

    [Required]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Required]
    public DateTime CreatedDate { get; set; }

    // nullable
    public DateTime? DueDate { get; set; }

    // add tags and comments

    [Required]
    public DTOs.TaskStatus Status { get; set; }

    [ForeignKey("TodoList")] // Refers to the navigation property name here
    public int TodoListId { get; set; }

    // Navigation property back to the TodoListEntity
    public TodoListEntity? TodoList { get; set; }
}
