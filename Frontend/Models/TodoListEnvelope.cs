using System.Text.Json.Serialization;

namespace Frontend.Models;

public sealed class TodoListEnvelope
{
    [JsonPropertyName("items")]
    public List<TodoItemDto> Items { get; set; } = [];
}
