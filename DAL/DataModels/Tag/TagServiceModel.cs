using System.ComponentModel.DataAnnotations;
using DAL.DataModels.Task;
using DAL.Entities.Task;

namespace DAL.DataModels.Tag;

public class TagServiceModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tag name is required.")]
    public string? Name { get; set; }

    // navigation property
    public ICollection<TaskServiceModel>? Tasks { get; private set; }
        = new List<TaskServiceModel>();

    public static TagServiceModel ToServiceModel(TagEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TagServiceModel
        {
            Name = entity.Name,

            Tasks = entity.Tasks?.Select(t => TaskServiceModel.ToServiceModel(t)).ToList(),
        };
    }
}
