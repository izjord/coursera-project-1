namespace UserManagementAPI.Middleware;

public class ApiKeyAuthMiddleware
{
    private const string AuthHeader = "Authorization";
    private const string BearerPrefix = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyAuthMiddleware> _logger;
    private readonly string _validToken;

    public ApiKeyAuthMiddleware(
        RequestDelegate next,
        ILogger<ApiKeyAuthMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _validToken = configuration["Authentication:ApiToken"]
            ?? throw new InvalidOperationException("Authentication:ApiToken is not configured.");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Swagger UI and its spec endpoint are accessible without a token
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(AuthHeader, out var headerValue))
        {
            await RejectAsync(context, "Authorization header is missing.");
            return;
        }

        var header = headerValue.ToString();

        if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            await RejectAsync(context, "Authorization header must use the Bearer scheme.");
            return;
        }

        var token = header[BearerPrefix.Length..].Trim();

        if (token != _validToken)
        {
            _logger.LogWarning("Rejected request to {Path} — invalid token", context.Request.Path);
            await RejectAsync(context, "Invalid token.");
            return;
        }

        await _next(context);
    }

    private static async Task RejectAsync(HttpContext context, string reason)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = $"Unauthorized. {reason}" });
    }
}
