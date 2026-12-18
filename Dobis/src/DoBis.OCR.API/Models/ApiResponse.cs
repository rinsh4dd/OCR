namespace DoBis.OCR.API.Models;

/// <summary>
/// Common wrapper for every API response, success or error, so the frontend
/// can always read the same shape: { success, message, data, errors }.
/// </summary>
public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    IReadOnlyList<string>? Errors)
{
    public static ApiResponse<T> Ok(T data, string message = "Success") =>
        new(true, message, data, null);

    public static ApiResponse<T> Fail(string message, IReadOnlyList<string>? errors = null) =>
        new(false, message, default, errors ?? [message]);
}

/// <summary>Non-generic shortcut for error responses that carry no data.</summary>
public static class ApiResponse
{
    public static ApiResponse<object> Fail(string message, IReadOnlyList<string>? errors = null) =>
        ApiResponse<object>.Fail(message, errors);
}
