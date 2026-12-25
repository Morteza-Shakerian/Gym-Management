using GymManagement.Application;
using GymManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Api.Extensions;

public static class WebApplicationExtensions
{
    public static void UseAppPipeline(this WebApplication app)
    {
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
    }

    public static async Task MigrateAndSeedDevAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment()) return;

        using var scope = app.Services.CreateScope();
        var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        await scope.ServiceProvider.GetRequiredService<GymDbContext>().Database.MigrateAsync();

        var userName = cfg["Seed:AdminUserName"];
        var password = cfg["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(password))
            await scope.ServiceProvider.GetRequiredService<AuthService>().EnsureAdminAsync(userName, password);
    }
}