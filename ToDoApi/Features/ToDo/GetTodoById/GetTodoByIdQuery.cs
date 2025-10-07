using MediatR;
using ToDoApi.Models.Entities;
namespace ToDoApi.Features.ToDo.GetToDoById
{
    public record GetTodoByIdQuery(long id) : IRequest<TodoItem?>;
}
