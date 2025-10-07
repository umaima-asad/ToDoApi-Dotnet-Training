using MediatR;
using NuGet.Protocol.Plugins;
using ToDoApi.Data;
using ToDoApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;


namespace ToDoApi.Features.ToDo.GetToDoById
{
    public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoItem?>
    {
        private readonly TodoContext _context;
        public GetTodoByIdQueryHandler(TodoContext context)
        {
            _context = context;
        }

        public async Task<TodoItem?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
        {
            var todoItem = await _context.TodoItems.FindAsync(request.id);
            return todoItem;
        }


    }
}

