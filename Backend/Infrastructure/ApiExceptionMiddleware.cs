using FluentValidation;
using Serilog;

namespace Backend.Infrastructure;

public sealed class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ApiExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException exception)
        {
            Log.Warning(exception, "Validation failed");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(string.Join(Environment.NewLine, exception.Errors.Select(error => error.ErrorMessage)));
        }
        catch (BusinessRuleException exception)
        {
            Log.Warning(exception, "Business rule violation");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(exception.Message);
        }
        catch (EntityNotFoundException exception)
        {
            Log.Warning(exception, "Entity not found");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(exception.Message);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "Unhandled exception");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Something went wrong while processing the request.");
        }
    }
}
