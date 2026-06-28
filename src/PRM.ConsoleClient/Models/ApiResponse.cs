namespace PRM.ConsoleClient.Models;

public class ApiResponse<T>
{
    public bool IsSuccess { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }

    public static ApiResponse<T> Ok(T data) => new() { IsSuccess = true, Data = data };
    public static ApiResponse<T> Fail(string error) => new() { IsSuccess = false, Error = error };
}
