using Models.Entities;
using WebApi.DTOs;

namespace WebApi.Mappings;

// assuming that input to this class is not gonna be null
public static class TodoListMapper
{
    // cannot be instantiated, therefore no need for a constructor
    // no need for a static constructor either since there's no
    // fields or anything to initialize in this specific class
    public static TodoListDto ToDto(TodoListEntity todoListEntity)
    {
        ArgumentNullException.ThrowIfNull(todoListEntity);

        return new TodoListDto
        {
            Id = todoListEntity.Id,
            Title = todoListEntity.Title,
            Description = todoListEntity.Description,
        };
    }

    public static TodoListEntity ToEntity(TodoListDto todoListDto)
    {
        ArgumentNullException.ThrowIfNull(todoListDto);

        return new TodoListEntity
        {
            Id = todoListDto.Id,
            Title = todoListDto.Title,
            Description = todoListDto.Description,
        };
    }

    public static TodoListResponseDto ToResponseDto(TodoListDto todoListDto)
    {
        ArgumentNullException.ThrowIfNull(todoListDto);

        return new TodoListResponseDto
        {
            Id = todoListDto.Id,
            Title = todoListDto.Title,
            Description = todoListDto.Description,
        };
    }
}
