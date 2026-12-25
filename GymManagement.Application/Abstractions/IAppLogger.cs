namespace GymManagement.Application;

public interface IAppLogger
{
    void LogException(Exception ex, string correlationId, string path);
    void LogRequest(string method, string path, int status, long durationMs, string correlationId);
    Task<List<LogEntry>> RecentAsync(int take);
}