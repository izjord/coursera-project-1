using Microsoft.OpenApi.Models;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "UserManagement API", Version = "v1" });

    // Adds a Bearer token input to Swagger UI so you can authorise from the browser
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Enter your API token (e.g. the value from Authentication:ApiToken in appsettings).",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            []
        }
    });
});

builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// ── Middleware pipeline ────────────────────────────────────────────────────────
// Order is significant in ASP.NET Core: each registered middleware wraps everything
// that follows it, so the first registered middleware is the outermost wrapper.

// 1. Error handling — outermost so it catches exceptions from all downstream middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Authentication — runs before any business logic; rejects unauthorised requests early
app.UseMiddleware<ApiKeyAuthMiddleware>();

// 3. Logging — innermost; records only authenticated, successfully-routed requests
app.UseMiddleware<RequestLoggingMiddleware>();
// ──────────────────────────────────────────────────────────────────────────────

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
