using System.Text;
using GymManagement.Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GymManagement.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddJwtAuthentication();
        services.AddAuthorization();
        services.AddControllersAndValidation();
        return services;
    }

    private static void AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
            {
                var settings = jwtOptions.Value;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, ValidIssuer = settings.Issuer,
                    ValidateAudience = true, ValidAudience = settings.Audience,
                    ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    NameClaimType = "name", RoleClaimType = "role"
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async c =>
                    {
                        c.HandleResponse();
                        await ErrorWriter.WriteAsync(c.HttpContext, 401, "احراز هویت لازم است یا توکن منقضی شده است");
                    },
                    OnForbidden = c => ErrorWriter.WriteAsync(c.HttpContext, 403, "دسترسی به این بخش مجاز نیست")
                };
            });
    }

    private static void AddControllersAndValidation(this IServiceCollection services)
    {
        services.AddControllers(o => o.Filters.Add<ValidationFilter>())
            .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = ctx =>
            {
                var errors = ctx.ModelState.Where(e => e.Value!.Errors.Count > 0)
                    .ToDictionary(e => e.Key, e => e.Value!.Errors.Select(_ => "مقدار نامعتبر است").ToArray());
                return new ObjectResult(ApiResult.Fail(400, "درخواست نامعتبر است", ctx.HttpContext.TraceIdentifier,
                        errors))
                    { StatusCode = 400 };
            });
    }
}