using System.ComponentModel.DataAnnotations;
using DAL.DataModels;
using DAL.Entities.TodoItem;

namespace DAL.Entities;

public class TodoListEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    public string? Description { get; set; }

    // TODO: most likely gonna have to add a userid as well here

    // navigation property
    public ICollection<TodoItemEntity>? Tasks { get; }

    public static TodoListEntity ToEntity(TodoListServiceModel serviceModel)
    {
        ArgumentNullException.ThrowIfNull(serviceModel);

        return new TodoListEntity
        {
            Id = serviceModel.Id,
            Title = serviceModel.Title,
            Description = serviceModel.Description,
        };
    }
}
