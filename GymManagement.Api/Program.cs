using GymManagement.Api;
using GymManagement.Api.Extensions;
using GymManagement.Application;
using GymManagement.Infrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddApi();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "فقط accessToken را وارد کنید (کلمه Bearer را ننویسید)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

await app.MigrateAndSeedDevAsync();

app.UseAppPipeline();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();