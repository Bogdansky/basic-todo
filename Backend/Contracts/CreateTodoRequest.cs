namespace Backend.Contracts;

public sealed class CreateTodoRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
