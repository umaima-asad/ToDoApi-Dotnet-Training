using MediatR;
namespace ToDoApi.Features.ToDo.DeleteToDo
{
    public record DeleteToDoByIdCommand(long id) : IRequest<bool>;
}
