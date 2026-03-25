using Backend.Models;

namespace Backend.Persistence;

public interface ITodoRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task SaveAllAsync(IEnumerable<TodoItem> items, CancellationToken cancellationToken = default);
}
