using System.ComponentModel.DataAnnotations;

namespace DAL.DataModels.Task;

public class TaskCreateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime? DueDate { get; set; }

    public static TaskCreateDto ToCreateDto(TaskServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TaskCreateDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
            DueDate = serviceModel.DueDate,
        };
    }
}
