using System.ComponentModel.DataAnnotations;
using DAL.DataModels.Task;
using DAL.DataModels.TodoList.Dtos;
using DAL.Entities.TodoList;

namespace DAL.DataModels.TodoList;

public class TodoListServiceModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public ICollection<TaskServiceModel>? Tasks { get; private set; }
        = new List<TaskServiceModel>();

    public static TodoListServiceModel ToServiceModel(TodoListEntity entity, bool includeTasks = true)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TodoListServiceModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,

            Tasks = includeTasks ? entity.Tasks?.Select(t => TaskServiceModel.ToServiceModel(t, false)).ToList() : null,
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
