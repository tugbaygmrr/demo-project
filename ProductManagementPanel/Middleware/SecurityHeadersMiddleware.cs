namespace ProductManagementPanel.Middleware;

/// <summary>
/// Adds common security response headers on every request. The CSP is
/// deliberately permissive enough for the app's CDN assets and inline
/// scripts/styles, while still restricting where resources may load from.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        // Content Security Policy — whitelist the CDNs and fonts we actually use.
        headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
            "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net data:; " +
            "img-src 'self' data:; " +
            "connect-src 'self'; " +
            "base-uri 'self'; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'";

        headers["X-Content-Type-Options"] = "nosniff";           // stop MIME sniffing
        headers["X-Frame-Options"] = "DENY";                     // anti-clickjacking (legacy)
        headers["Referrer-Policy"] = "no-referrer";              // don't leak URLs
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        headers["X-XSS-Protection"] = "0";                       // rely on CSP, disable legacy filter

        await _next(context);
    }
}

public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        => app.UseMiddleware<SecurityHeadersMiddleware>();
}
