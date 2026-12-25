namespace GymManagement.Application;

public record LogEntry(
    string Kind,
    DateTime Timestamp,
    string? Method,
    string? Path,
    int? Status,
    long? DurationMs,
    string? CorrelationId,
    string? Message);