using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DAL.DataModels.Task;
using DAL.DataModels.TodoList;
using DAL.Entities.TodoList;

namespace DAL.Entities.Task;

public enum TaskStatus
{
    NotStarted,
    InProgress,
    Completed,
}

public class TaskEntity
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

    // navigation properties
    public TodoListEntity? TodoList { get; set; }

    public ICollection<TagEntity>? Tags { get; private set; }
        = new List<TagEntity>();

    public ICollection<CommentEntity>? Comments { get; private set; }
        = new List<CommentEntity>();

    public static TaskEntity ToEntity(TaskServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        // shouldn't be a problem
        /*if (serviceModel.TodoList is null)
        {
            throw new InvalidOperationException("TodoList can't be null");
        }*/

        return new TaskEntity
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
            CreatedDate = serviceModel.CreatedDate,
            DueDate = serviceModel.DueDate,
            Status = serviceModel.Status,
            TodoListId = serviceModel.TodoListId,
            TodoList = serviceModel.TodoList is null ? null : TodoListEntity.ToEntity(serviceModel.TodoList),

            // note: tags and comments collections will be managed by ef core
        };
    }
}
