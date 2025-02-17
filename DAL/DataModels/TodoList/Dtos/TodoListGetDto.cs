using System.ComponentModel.DataAnnotations;

namespace DAL.DataModels.TodoList.Dtos;

public class TodoListGetDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public static TodoListGetDto ToGetDto(TodoListServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TodoListGetDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
        };
    }
}
