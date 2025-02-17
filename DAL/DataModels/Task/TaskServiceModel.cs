using System.ComponentModel.DataAnnotations;
using DAL.DataModels.Comment;
using DAL.DataModels.Tag;
using DAL.DataModels.TodoList;
using DAL.Entities.Task;
using TaskStatus = DAL.Entities.Task.TaskStatus;

namespace DAL.DataModels.Task;

public class TaskServiceModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime CreatedDate { get; set; }

    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime? DueDate { get; set; }

    [Required]
    [EnumDataType(typeof(TaskStatus))]
    public TaskStatus Status { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "TodoList ID is required")]
    public int TodoListId { get; set; }

    // navigation properties
    public TodoListServiceModel? TodoList { get; set; }

    public ICollection<TagServiceModel> Tags { get; private set; }
        = new List<TagServiceModel>();

    public ICollection<CommentServiceModel> Comments { get; private set; }
        = new List<CommentServiceModel>();

    // business logic properties
    public bool IsOverdue => this.DueDate.HasValue && this.DueDate.Value < DateTime.UtcNow;

    public int TotalComments => this.Comments?.Count ?? 0;

    public bool HasTags => this.Tags?.Count > 0;

    // public TimeSpan? TimeUntilDue => this.DueDate?.Subtract(DateTime.UtcNow);

    public static TaskServiceModel ToServiceModel(TaskEntity entity, bool includeTodoList = true)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.TodoList is null)
        {
            throw new InvalidOperationException("TodoList can't be null");
        }

        return new TaskServiceModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            CreatedDate = entity.CreatedDate,
            DueDate = entity.DueDate,
            Status = entity.Status,
            TodoListId = entity.TodoListId,
            TodoList = includeTodoList ? TodoListServiceModel.ToServiceModel(entity.TodoList, false) : null,

            // can in fact be null (therefore empty)
            Tags = entity.Tags?.Select(t => TagServiceModel.ToServiceModel(t)).ToList()
                ?? new List<TagServiceModel>(),
            Comments = entity.Comments?.Select(c => CommentServiceModel.ToServiceModel(c)).ToList()
                ?? new List<CommentServiceModel>(),
        };
    }

    public static TaskServiceModel ToServiceModel(TaskCreateDto createDto)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        return new TaskServiceModel
        {
            Id = createDto.Id,
            Title = createDto.Title,
            Description = createDto.Description,
            DueDate = createDto.DueDate,
        };
    }

    public static TaskServiceModel ToServiceModel(TaskUpdateDto updateDto)
    {
        ArgumentNullException.ThrowIfNull(updateDto);

        return new TaskServiceModel
        {
            Id= updateDto.Id,
            Title = updateDto.Title,
            Description = updateDto.Description,
            DueDate = updateDto.DueDate,
        };
    }
}
