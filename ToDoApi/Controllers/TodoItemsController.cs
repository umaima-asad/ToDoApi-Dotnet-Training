using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using ToDoApi.Data;
using ToDoApi.Features.ToDo.CreateToDo;
using ToDoApi.Features.ToDo.DeleteToDo;
using ToDoApi.Features.ToDo.GetToDo;
using ToDoApi.Features.ToDo.GetToDoById;
using ToDoApi.Features.ToDo.PutToDo;
using ToDoApi.Models.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TodoApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoItemsController : ControllerBase
{
    private readonly ISender _sender;

    public TodoItemsController(TodoContext context, ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems()
    {
        var item = await _sender.Send(new GetTodoQuery());
        return Ok(item);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(long id)
    {
        var item = await _sender.Send(new GetTodoByIdQuery(id));
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutTodoItem(long id, [FromBody] UpdateTodoDTO Todo)
    {
        var item = await _sender.Send(new PutTodoByIdCommand(id, Todo.Name, Todo.IsComplete));
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(CreateToDoCommand command)
    {
        var id = await _sender.Send(command);
        return Ok(id);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(long id)
    {
        var item = await _sender.Send(new DeleteToDoByIdCommand(id));
        if (item == false)
            return NotFound();
        return Ok(true);
    }


    //[HttpPatch("{id}")]
    //public async Task<ActionResult<TodoItem>> PatchToDoItem(long id, bool isComp)
    //{
    //    var todoItem = await _context.TodoItems.FindAsync(id);
    //    if (todoItem == null)
    //    {
    //        return NotFound();
    //    }
    //    todoItem.IsComplete = isComp;
    //    _context.Entry(todoItem).State = EntityState.Modified;
    //    await _context.SaveChangesAsync();
    //    return NoContent();
    //}

}