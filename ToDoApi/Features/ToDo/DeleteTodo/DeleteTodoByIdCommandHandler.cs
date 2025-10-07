using MediatR;
using NuGet.Protocol.Plugins;
using ToDoApi.Data;
using ToDoApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;


namespace ToDoApi.Features.ToDo.DeleteToDo
{
    public class DeleteToDoByIdCommandHandler : IRequestHandler<DeleteToDoByIdCommand, bool>
    {
        private readonly TodoContext _context;
        public DeleteToDoByIdCommandHandler(TodoContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteToDoByIdCommand request, CancellationToken cancellationToken)
        {
            var todoItem = await _context.TodoItems.FindAsync(request.id);
            if (todoItem == null)
            {
                return false;
            }
            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

