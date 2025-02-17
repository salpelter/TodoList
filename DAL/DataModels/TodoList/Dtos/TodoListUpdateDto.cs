using System.ComponentModel.DataAnnotations;

namespace DAL.DataModels.TodoList.Dtos;

public class TodoListUpdateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public static TodoListUpdateDto ToUpdateDto(TodoListServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TodoListUpdateDto
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
        };
    }

    public static TodoListUpdateDto ToUpdateDto(TodoListGetDto getDto)
    {
        ArgumentNullException.ThrowIfNull(getDto);

        return new TodoListUpdateDto
        {
            Id = getDto.Id,
            Title = getDto.Title,
            Description = getDto.Description,
        };
    }
}
