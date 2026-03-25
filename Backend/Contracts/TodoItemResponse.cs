using System.Text.Json.Serialization;

namespace Backend.Contracts;

public sealed class TodoItemResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("created_date")]
    public DateTime CreatedDate { get; init; }

    [JsonPropertyName("updated_date")]
    public DateTime? UpdatedDate { get; init; }

    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;
}
