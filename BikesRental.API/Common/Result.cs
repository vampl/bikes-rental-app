namespace BikesRental.API.Common;

public class Result<T>(bool success, T? value = default, string? error = null)
{
    public bool Success { get; init; } = success;
        
    public T? Value { get; init; } = value;
        
    public string? Error { get; init; } = error;
        
    public static Result<T> Ok() => new(true);
    public static Result<T> Ok(T value) => new(true, value);
        
    public static Result<T> Fail(string? error = null) => new(false, default, error);
}
