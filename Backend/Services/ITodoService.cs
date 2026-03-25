using Backend.Contracts;

namespace Backend.Services;

public interface ITodoService
{
    Task<TodoListResponse> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TodoItemResponse> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);

    Task<TodoItemResponse> UpdateAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
