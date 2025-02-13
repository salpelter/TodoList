using System.ComponentModel.DataAnnotations;
using DAL.Entities;

namespace DAL.DataModels;

public class TodoListServiceModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public static TodoListServiceModel ToServiceModel(TodoListEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TodoListServiceModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
        };
    }

    public static TodoListServiceModel ToServiceModel(TodoListCreateDto createDto)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        return new TodoListServiceModel
        {
            Id = createDto.Id,
            Title = createDto.Title,
            Description = createDto.Description,
        };
    }

    public static TodoListServiceModel ToServiceModel(TodoListUpdateDto updateDto)
    {
        ArgumentNullException.ThrowIfNull(updateDto);

        return new TodoListServiceModel
        {
            Id = updateDto.Id,
            Title = updateDto.Title,
            Description = updateDto.Description,
        };
    }
}
