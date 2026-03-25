namespace Frontend.Models;

public sealed class TodoCreateRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
