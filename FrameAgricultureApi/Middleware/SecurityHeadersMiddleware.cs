namespace FrameAgricultureApi.Middleware;

/// <summary>
/// Applies the security headers shared by all responses.
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Creates middleware for the next request handler and hosting environment.
    /// </summary>
    public SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment environment)
    {
        _next = next;
        _environment = environment;
    }

    /// <summary>
    /// Adds security headers when the response starts, including handled errors.
    /// </summary>
    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            // Keep the documentation interface's scripts, styles and requests available.
            headers.ContentSecurityPolicy = "base-uri 'self'; object-src 'none'; frame-ancestors 'none'";

            if (!_environment.IsDevelopment())
            {
                // The deployment proxy may terminate secure connections before they reach the application.
                headers.StrictTransportSecurity = "max-age=31536000";
            }

            return Task.CompletedTask;
        });

        return _next(context);
    }
}