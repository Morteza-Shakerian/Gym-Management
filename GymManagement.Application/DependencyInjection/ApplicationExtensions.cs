using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagement.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<AuthService>();
        services.AddScoped<AuthService>();
        services.AddScoped(typeof(PersonService<>));
        services.AddScoped<MemberService>();
        services.AddScoped<PlanService>();
        services.AddScoped<SubscriptionService>();
        services.AddScoped<DashboardService>();
        return services;
    }
}