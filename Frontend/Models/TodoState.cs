namespace Frontend.Models;

public enum TodoState
{
    Todo,
    InProgress,
    Done
}

public static class TodoStateExtensions
{
    public static string ToApiValue(this TodoState state) => state.ToString();

    public static TodoState Parse(string? value)
    {
        return Enum.TryParse<TodoState>(value, ignoreCase: true, out var parsed)
            ? parsed
            : TodoState.Todo;
    }
}
