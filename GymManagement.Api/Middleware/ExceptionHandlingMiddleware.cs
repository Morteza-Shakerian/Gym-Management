using GymManagement.Application;

namespace GymManagement.Api;

public class ExceptionHandlingMiddleware(RequestDelegate next, IAppLogger log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (AppException e)
        {
            await ErrorWriter.WriteAsync(ctx, e.Status, e.Message, e.Errors);
        }
        catch (Exception e)
        {
            log.LogException(e, ctx.TraceIdentifier, ctx.Request.Path.Value ?? "");
            await ErrorWriter.WriteAsync(ctx, 500, "خطای داخلی سرور رخ داد");
        }
    }
}