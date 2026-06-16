namespace DICAPI.Servicios.Api;

public sealed record ApiResponse(bool Success, string Message, object? Data = null)
{
    public static ApiResponse Ok(string message, object? data = null) => new(true, message, data);
    public static ApiResponse Fail(string message) => new(false, message);
}
