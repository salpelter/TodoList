using System.ComponentModel.DataAnnotations;
using DAL.DataModels.TodoList;
using DAL.Entities.Task;

namespace DAL.Entities.TodoList;

public class TodoListEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    // navigation property
    public ICollection<TaskEntity>? Tasks { get; private set; }
        = new List<TaskEntity>();

    public static TodoListEntity ToEntity(TodoListServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TodoListEntity
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
            // note: tasks collection will be managed by ef core
        };
    }
}
