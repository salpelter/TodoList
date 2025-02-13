namespace DAL.DataModels;

// TODO: validation
public class TodoListUpdateDto
{
    public int Id { get; set; }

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
}
