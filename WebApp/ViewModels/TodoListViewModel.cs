using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class TodoListViewModel
{
    public int Id { get; set; }

    [Required]
    public string? Title { get; set; }

    public string? Description { get; set; }
}
