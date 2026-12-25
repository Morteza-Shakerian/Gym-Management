namespace GymManagement.Api;

public static class ErrorWriter
{
    public static Task WriteAsync(HttpContext c, int status, string message,
        Dictionary<string, string[]>? errors = null)
    {
        c.Response.StatusCode = status;
        return c.Response.WriteAsJsonAsync(ApiResult.Fail(status, message, c.TraceIdentifier, errors));
    }
}