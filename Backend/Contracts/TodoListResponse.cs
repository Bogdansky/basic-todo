using System.Text.Json.Serialization;

namespace Backend.Contracts;

public sealed class TodoListResponse
{
    [JsonPropertyName("items")]
    public IReadOnlyList<TodoItemResponse> Items { get; init; } = [];
}
