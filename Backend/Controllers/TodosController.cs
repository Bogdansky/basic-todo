using Backend.Contracts;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public Task<TodoListResponse> GetAsync(CancellationToken cancellationToken)
    {
        return _todoService.GetAllAsync(cancellationToken);
    }

    [HttpPost]
    public Task<TodoItemResponse> CreateAsync([FromBody] CreateTodoRequest request, CancellationToken cancellationToken)
    {
        return _todoService.CreateAsync(request, cancellationToken);
    }

    [HttpPut("{id:int}")]
    public Task<TodoItemResponse> UpdateAsync(int id, [FromBody] UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        return _todoService.UpdateAsync(id, request, cancellationToken);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await _todoService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
