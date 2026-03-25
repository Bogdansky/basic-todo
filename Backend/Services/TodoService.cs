using Backend.Contracts;
using Backend.Infrastructure;
using Backend.Models;
using Backend.Persistence;
using FluentValidation;
using Serilog;

namespace Backend.Services;

public sealed class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;
    private readonly IValidator<CreateTodoRequest> _createValidator;
    private readonly IValidator<UpdateTodoRequest> _updateValidator;

    public TodoService(
        ITodoRepository todoRepository,
        IValidator<CreateTodoRequest> createValidator,
        IValidator<UpdateTodoRequest> updateValidator)
    {
        _todoRepository = todoRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<TodoListResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _todoRepository.GetAllAsync(cancellationToken);
        var ordered = items
            .OrderByDescending(item => item.UpdatedDate ?? item.CreatedDate)
            .ThenByDescending(item => item.CreatedDate)
            .Select(Map)
            .ToList();

        return new TodoListResponse
        {
            Items = ordered
        };
    }

    public async Task<TodoItemResponse> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var items = (await _todoRepository.GetAllAsync(cancellationToken)).ToList();
        var nextId = items.Count == 0 ? 1 : items.Max(item => item.Id) + 1;
        var newItem = new TodoItem
        {
            Id = nextId,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = null,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            State = TodoState.Todo
        };

        items.Add(newItem);
        await _todoRepository.SaveAllAsync(items, cancellationToken);
        Log.Information("Created todo item {TodoId}", newItem.Id);

        return Map(newItem);
    }

    public async Task<TodoItemResponse> UpdateAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var items = (await _todoRepository.GetAllAsync(cancellationToken)).ToList();
        var item = items.FirstOrDefault(candidate => candidate.Id == id)
            ?? throw new EntityNotFoundException("The requested TODO item was not found.");

        if (!Enum.TryParse<TodoState>(request.State, true, out var newState))
        {
            throw new BusinessRuleException("Please choose a valid state.");
        }

        var normalizedTitle = request.Title.Trim();
        var normalizedDescription = request.Description.Trim();
        var titleChanged = !string.Equals(item.Title, normalizedTitle, StringComparison.Ordinal);
        var descriptionChanged = !string.Equals(item.Description, normalizedDescription, StringComparison.Ordinal);
        var stateChanged = item.State != newState;

        if (item.State != TodoState.Todo && (titleChanged || descriptionChanged))
        {
            throw new BusinessRuleException("Title and description can only be changed while the item is in TODO.");
        }

        if (stateChanged && Math.Abs((int)item.State - (int)newState) != 1)
        {
            throw new BusinessRuleException("You can only move a TODO item to a neighboring state.");
        }

        item.Title = normalizedTitle;
        item.Description = normalizedDescription;
        item.State = newState;
        item.UpdatedDate = DateTime.UtcNow;

        await _todoRepository.SaveAllAsync(items, cancellationToken);
        Log.Information("Updated todo item {TodoId}", item.Id);

        return Map(item);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var items = (await _todoRepository.GetAllAsync(cancellationToken)).ToList();
        var item = items.FirstOrDefault(candidate => candidate.Id == id)
            ?? throw new EntityNotFoundException("The requested TODO item was not found.");

        items.Remove(item);
        await _todoRepository.SaveAllAsync(items, cancellationToken);
        Log.Information("Deleted todo item {TodoId}", id);
    }

    private static TodoItemResponse Map(TodoItem item)
    {
        return new TodoItemResponse
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            CreatedDate = DateTime.SpecifyKind(item.CreatedDate, DateTimeKind.Utc),
            UpdatedDate = item.UpdatedDate.HasValue ? DateTime.SpecifyKind(item.UpdatedDate.Value, DateTimeKind.Utc) : null,
            State = item.State.ToString()
        };
    }
}
