namespace Backend.Contracts;

public sealed class UpdateTodoRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;
}
