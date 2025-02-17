using DAL.DataModels.TodoList.Dtos;

namespace WebApp.ViewModels;

public class TodoListsViewModel
{
    public ICollection<TodoListGetDto>? TodoLists { get; init; }

    public PagingInfo? PagingInfo { get; set; }
}
