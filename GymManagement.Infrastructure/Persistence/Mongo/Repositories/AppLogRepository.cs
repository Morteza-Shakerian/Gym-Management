using GymManagement.Application;
using GymManagement.Domain;
using MongoDB.Driver;

namespace GymManagement.Infrastructure;

public class AppLogRepository(MongoContext context) : IAppLogger
{
    private IMongoCollection<AppLog> Collection => context.Logs;

    private void Write(AppLog log) => _ = Task.Run(async () =>
    {
        try
        {
            await Collection.InsertOneAsync(log);
        }
        catch (Exception e)
        {
            Console.WriteLine("[Mongo log failed] " + e.Message);
        }
    });

    public void LogException(Exception ex, string correlationId, string path) =>
        Write(AppLog.CreateExceptionLog(ex, correlationId, path));

    public void LogRequest(string method, string path, int status, long durationMs, string correlationId) =>
        Write(AppLog.CreateRequestLog(method, path, status, durationMs, correlationId));

    public async Task<List<LogEntry>> RecentAsync(int take)
    {
        try
        {
            var docs = await Collection.Find(FilterDefinition<AppLog>.Empty)
                .SortByDescending(x => x.Timestamp)
                .Limit(take)
                .ToListAsync();

            return docs.Select(d => new LogEntry(d.Kind, d.Timestamp, d.Method, d.Path, d.StatusCode, d.DurationMs,
                    d.CorrelationId, d.Message))
                .ToList();
        }
        catch (Exception e) when (e is not AppException)
        {
            throw new AppException(503, "اتصال به MongoDB برقرار نیست");
        }
    }
}