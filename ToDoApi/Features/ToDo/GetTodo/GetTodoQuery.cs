using MediatR;
using ToDoApi.Models.Entities;
namespace ToDoApi.Features.ToDo.GetToDo
{
    public record GetTodoQuery: IRequest<IEnumerable<TodoItem>>;
}
