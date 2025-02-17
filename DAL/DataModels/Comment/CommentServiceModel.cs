using System.ComponentModel.DataAnnotations;
using DAL.DataModels.Task;
using DAL.Entities.Task;

namespace DAL.DataModels.Comment;

public class CommentServiceModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment cannot be empty.")]
    public string? Comment { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Task ID is required")]
    public int TaskId { get; set; }

    public TaskServiceModel? Task { get; set; }

    public static CommentServiceModel ToServiceModel(CommentEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new CommentServiceModel
        {
            Id = entity.Id,
            Comment = entity.Comment,
            TaskId = entity.TaskId,
        };
    }
}
