using System.ComponentModel.DataAnnotations;
using DAL.DataModels;

namespace WebApp.ViewModels;

public class TodoListViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public static TodoListViewModel ToViewModel(TodoListGetDto getDto)
    {
        ArgumentNullException.ThrowIfNull(getDto);

        return new TodoListViewModel
        {
            Id = getDto.Id,
            Title = getDto.Title,
            Description = getDto.Description,
        };
    }

    public static TodoListViewModel ToViewModel(TodoListCreateDto createDto)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        return new TodoListViewModel
        {
            Id = createDto.Id,
            Title = createDto.Title,
            Description = createDto.Description,
        };
    }

    public static TodoListViewModel ToViewModel(TodoListUpdateDto updateDto)
    {
        ArgumentNullException.ThrowIfNull(updateDto);

        return new TodoListViewModel
        {
            Id = updateDto.Id,
            Title = updateDto.Title,
            Description = updateDto.Description,
        };
    }
}
