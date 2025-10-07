using MediatR;
using NuGet.Protocol.Plugins;
using ToDoApi.Data;
using ToDoApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;


namespace ToDoApi.Features.ToDo.CreateToDo
{
    public class CreateToDoCommandHandler : IRequestHandler<CreateToDoCommand, long>
    {
        private readonly TodoContext _context;
        public CreateToDoCommandHandler(TodoContext context)
        {
            _context = context;
        }

        public async Task<long> Handle(CreateToDoCommand request, CancellationToken cancellationToken)
        {
            var todoitem = new TodoItem
            {
                Name = request.Name,
                IsComplete = request.isComplete
            };
            _context.TodoItems.Add(todoitem);
            await _context.SaveChangesAsync();

            return todoitem.Id;
        }
    }
}

