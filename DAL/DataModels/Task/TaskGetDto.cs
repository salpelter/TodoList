using System.ComponentModel.DataAnnotations;
using TaskStatus = DAL.Entities.Task.TaskStatus;

namespace DAL.DataModels.Task;

public class TaskGetDto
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

    public static TaskGetDto ToGetDto(TaskServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TaskGetDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
            CreatedDate = serviceModel.CreatedDate,
            DueDate = serviceModel.DueDate,
            Status = serviceModel.Status,
        };
    }
}
