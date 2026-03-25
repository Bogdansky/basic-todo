namespace Backend.Models;

public sealed class TodoItem
{
    public int Id { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TodoState State { get; set; } = TodoState.Todo;
}
