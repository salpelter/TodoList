namespace WebApi.DTOs;

public class TodoListResponseDto
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    // Include additional API-specific properties
}
