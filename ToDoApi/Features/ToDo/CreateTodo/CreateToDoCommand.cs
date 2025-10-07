using MediatR;
namespace ToDoApi.Features.ToDo.CreateToDo
{
    public record CreateToDoCommand(string Name, bool isComplete) : IRequest<long>;
}
