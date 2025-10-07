using MediatR;
using NuGet.Protocol.Plugins;
using ToDoApi.Data;
using ToDoApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;


namespace ToDoApi.Features.ToDo.PutToDo
{
    public class PutTodoByIdCommandHandler : IRequestHandler<PutTodoByIdCommand, TodoItem?>
    {
        private readonly TodoContext _context;
        public PutTodoByIdCommandHandler(TodoContext context)
        {
            _context = context;
        }

        public async Task<TodoItem?> Handle(PutTodoByIdCommand request, CancellationToken cancellationToken)
        {
            var todoItem = await _context.TodoItems.FindAsync(request.id);
            if (todoItem == null)
            {
                return null;
            }
            Console.WriteLine($"Updating Todo {request.id} -> Name: {request.Name}, IsComplete: {request.isComplete}");

            todoItem.Name = request.Name ?? todoItem.Name;
            todoItem.IsComplete = request.isComplete ?? todoItem.IsComplete;
            await _context.SaveChangesAsync();
            return todoItem;
        }


    }
}

