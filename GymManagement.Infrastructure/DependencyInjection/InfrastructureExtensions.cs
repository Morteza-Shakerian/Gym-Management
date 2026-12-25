using GymManagement.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GymManagement.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthenticationInfrastructure(configuration);

        services.AddDbContext<GymDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("Postgres")));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddMongo(configuration);

        return services;
    }

    private static void AddAuthenticationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetRequiredSection(JwtSettings.SectionName))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Issuer), "Jwt:Issuer الزامی است")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "Jwt:Audience الزامی است")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Key) && s.Key.Length >= 32,
                "Jwt:Key باید حداقل ۳۲ کاراکتر باشد")
            .Validate(s => s.AccessMinutes > 0, "Jwt:AccessMinutes باید بزرگ‌تر از صفر باشد")
            .Validate(s => s.RefreshDays > 0, "Jwt:RefreshDays باید بزرگ‌تر از صفر باشد")
            .ValidateOnStart();

        services.AddSingleton<IPasswordService, PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
    }

    private static void AddMongo(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoSettings>(configuration.GetSection(MongoSettings.SectionName));

        MongoMappingConfig.Register();

        services.AddSingleton<MongoContext>();
        services.AddSingleton<IAppLogger, AppLogRepository>();
    }
}