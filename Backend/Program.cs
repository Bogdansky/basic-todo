using Backend.Configuration;
using Backend.Infrastructure;
using Backend.Persistence;
using Backend.Services;
using Backend.Validation;
using FluentValidation;
using Serilog;

var logTemplate = "[{Timestamp:dd-MM HH:mm:ss.fff}] | [{Level:u3}] | {Message:lj}{NewLine}{Exception}";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: logTemplate)
    .WriteTo.File(Path.Combine(AppContext.BaseDirectory, "logs", "backend-.log"), rollingInterval: RollingInterval.Day, outputTemplate: logTemplate)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    builder.Services.Configure<JsonStorageOptions>(builder.Configuration.GetSection("Storage"));
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
        {
            policy
                .WithOrigins("http://localhost:5149", "https://localhost:7025")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });
    builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoRequestValidator>();
    builder.Services.AddSingleton<ITodoRepository, JsonTodoRepository>();
    builder.Services.AddScoped<ITodoService, TodoService>();

    var app = builder.Build();

    app.UseMiddleware<ApiExceptionMiddleware>();
    app.UseCors("Frontend");
    app.UseAuthorization();
    app.MapControllers();
    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Backend startup failed");
}
finally
{
    Log.CloseAndFlush();
}
