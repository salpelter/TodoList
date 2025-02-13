using DAL.Entities.TodoItem;
using Microsoft.AspNetCore.Identity;

namespace DAL.Entities;

public class UserEntity : IdentityUser
{
    public string? FullName { get; set; }

    public ICollection<CommentEntity>? Comments { get; }
}
