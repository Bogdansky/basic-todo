using System.Net.Http.Json;
using System.Text.Json;
using Frontend.Models;

namespace Frontend.Services;

public sealed class TodoApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public TodoApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<TodoItemDto>> GetTodosAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("api/todos", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateExceptionAsync(response);
        }

        var envelope = await response.Content.ReadFromJsonAsync<TodoListEnvelope>(JsonOptions, cancellationToken);
        return envelope?.Items ?? [];
    }

    public async Task<TodoItemDto> CreateTodoAsync(string title, string description, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/todos", new TodoCreateRequest
        {
            Title = title,
            Description = description
        }, JsonOptions, cancellationToken);

        return await ReadItemAsync(response, cancellationToken);
    }

    public async Task<TodoItemDto> UpdateTodoAsync(int id, string title, string description, TodoState state, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/todos/{id}", new TodoUpdateRequest
        {
            Title = title,
            Description = description,
            State = state.ToApiValue()
        }, JsonOptions, cancellationToken);

        return await ReadItemAsync(response, cancellationToken);
    }

    public async Task DeleteTodoAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"api/todos/{id}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateExceptionAsync(response);
        }
    }

    private static async Task<TodoItemDto> ReadItemAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateExceptionAsync(response);
        }

        var item = await response.Content.ReadFromJsonAsync<TodoItemDto>(JsonOptions, cancellationToken);
        return item ?? throw new TodoApiException("The server returned an empty response.");
    }

    private static async Task<TodoApiException> CreateExceptionAsync(HttpResponseMessage response)
    {
        var message = await response.Content.ReadAsStringAsync();
        var fallback = $"Request failed with status code {(int)response.StatusCode}.";
        return new TodoApiException(string.IsNullOrWhiteSpace(message) ? fallback : message);
    }
}
