using System.ComponentModel.DataAnnotations;
using TaskStatus = DAL.Entities.Task.TaskStatus;

namespace DAL.DataModels.Task;

public class TaskUpdateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime? DueDate { get; set; }

    [Required]
    [EnumDataType(typeof(TaskStatus))]
    public TaskStatus Status { get; set; }

    public static TaskUpdateDto ToUpdateDto(TaskServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TaskUpdateDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
            DueDate = serviceModel.DueDate,
            Status = serviceModel.Status,
        };
    }
}
