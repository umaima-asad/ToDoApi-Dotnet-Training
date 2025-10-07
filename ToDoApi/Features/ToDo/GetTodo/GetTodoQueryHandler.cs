using MediatR;
using NuGet.Protocol.Plugins;
using ToDoApi.Data;
using ToDoApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;


namespace ToDoApi.Features.ToDo.GetToDo
{
    public class GetToDoQueryHandler : IRequestHandler<GetTodoQuery, IEnumerable<TodoItem>>
    {
        private readonly TodoContext _context;
        public GetToDoQueryHandler(TodoContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoItem>> Handle(GetTodoQuery request, CancellationToken cancellationToken)
        {
            var todolist = await _context.TodoItems.ToListAsync();
            return todolist;
        }


    }
}

