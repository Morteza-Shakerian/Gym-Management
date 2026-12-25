using System.Diagnostics;
using GymManagement.Application;

namespace GymManagement.Api;

public class RequestLoggingMiddleware(RequestDelegate next, IAppLogger log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        ctx.Response.Headers["X-Correlation-Id"] = ctx.TraceIdentifier;
        var sw = Stopwatch.StartNew();
        try
        {
            await next(ctx);
        }
        finally
        {
            sw.Stop();
            if (ctx.Request.Path.StartsWithSegments("/api"))
                log.LogRequest(ctx.Request.Method, ctx.Request.Path.Value ?? "", ctx.Response.StatusCode,
                    sw.ElapsedMilliseconds, ctx.TraceIdentifier);
        }
    }
}