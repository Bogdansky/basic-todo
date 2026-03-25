using System.Text.Json;
using Backend.Configuration;
using Backend.Models;
using Microsoft.Extensions.Options;

namespace Backend.Persistence;

public sealed class JsonTodoRepository : ITodoRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;

    public JsonTodoRepository(IOptions<JsonStorageOptions> options, IHostEnvironment environment)
    {
        _filePath = Path.GetFullPath(options.Value.FilePath, environment.ContentRootPath);
        var directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await using var stream = File.Open(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var items = await JsonSerializer.DeserializeAsync<List<TodoItem>>(stream, SerializerOptions, cancellationToken);
            return items ?? [];
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAllAsync(IEnumerable<TodoItem> items, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await using var stream = File.Open(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await JsonSerializer.SerializeAsync(stream, items, SerializerOptions, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }
}
