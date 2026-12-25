namespace GymManagement.Api;

public record ApiResult(bool Success, int Status, object? Data, ApiError? Error, string TraceId)
{
    public static ApiResult Ok(object? data, int status, string trace) => new(true, status, data, null, trace);
    public static ApiResult Fail(int status, string message, string trace, Dictionary<string, string[]>? errors = null) =>
        new(false, status, null, new ApiError(message, errors), trace);
}
