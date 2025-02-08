using Microsoft.AspNetCore.Identity;

namespace Models.DTOs;

public class User : IdentityUser
{
    public string? FullName { get; set; }
}
