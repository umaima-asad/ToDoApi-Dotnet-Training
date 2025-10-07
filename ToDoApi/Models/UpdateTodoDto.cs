namespace TodoApi.Models;

public class UpdateTodoDTO
{
    public string? Name { get; set; }
    public bool? IsComplete { get; set; }
}