namespace ToDoApi.Models.Entities;

public class TodoItem
{
    public  long Id { get; set; }
    public required string Name { get; set; } =string.Empty;
    public required bool IsComplete { get; set; } = false;
}
