using MediatR;
using ToDoApi.Models.Entities;
namespace ToDoApi.Features.ToDo.PutToDo
{
    public record PutTodoByIdCommand(long id, string? Name, bool? isComplete) : IRequest<TodoItem?>;
}
