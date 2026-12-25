namespace GymManagement.Domain;

public class AppLog
{
    public string? Id { get; private set; }
    public string Kind { get; private set; } = "";
    public DateTime Timestamp { get; private set; }
    public string? Method { get; private set; }
    public string? Path { get; private set; }
    public int? StatusCode { get; private set; }
    public long? DurationMs { get; private set; }
    public string? CorrelationId { get; private set; }
    public string? Message { get; private set; }

    private AppLog() { }

    public static AppLog CreateRequestLog(string method, string path, int status, long durationMs, string correlationId) =>
        new()
        {
            Kind = "Request",
            Timestamp = DateTime.UtcNow,
            Method = method,
            Path = path,
            StatusCode = status,
            DurationMs = durationMs,
            CorrelationId = correlationId
        };

    public static AppLog CreateExceptionLog(Exception exception, string correlationId, string path) =>
        new()
        {
            Kind = "Exception",
            Timestamp = DateTime.UtcNow,
            Path = path,
            CorrelationId = correlationId,
            Message = exception.ToString()
        };
}
