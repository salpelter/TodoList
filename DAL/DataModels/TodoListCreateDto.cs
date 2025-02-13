using System.ComponentModel.DataAnnotations;

namespace DAL.DataModels;

public class TodoListCreateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public static TodoListCreateDto ToCreateDto(TodoListServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TodoListCreateDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
        };
    }
}
