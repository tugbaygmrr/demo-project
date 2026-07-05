namespace ProductManagementPanel.Middleware;

/// <summary>
/// Global exception handler. Catches anything unhandled below it in the
/// pipeline, logs it with the request id, and redirects to a friendly error
/// page instead of leaking a stack trace to the user. Registered first so it
/// wraps the entire pipeline.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path} (TraceId: {TraceId})",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

            if (context.Response.HasStarted)
            {
                // Too late to change the response; let it propagate.
                throw;
            }

            context.Response.Clear();
            context.Response.Redirect("/Home/Error");
        }
    }
}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ErrorHandlingMiddleware>();
}
