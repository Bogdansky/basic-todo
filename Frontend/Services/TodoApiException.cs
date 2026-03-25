namespace Frontend.Services;

public sealed class TodoApiException : Exception
{
    public TodoApiException(string message) : base(message)
    {
    }
}
