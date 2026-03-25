namespace Frontend.Models;

public sealed class TodoUpdateRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string State { get; set; } = nameof(TodoState.Todo);
}
