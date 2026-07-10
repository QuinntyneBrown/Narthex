namespace Narthex.Api.Middleware;

/// <summary>
/// Adds standard hardening headers to every response: HSTS, no-sniff, a strict Referrer-Policy, a locked-down
/// Content-Security-Policy, and frame denial (L2-036). The API serves only JSON, so the CSP forbids all
/// content sources and framing.
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        headers["X-Frame-Options"] = "DENY";
        headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
        headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";

        await _next(context);
    }
}
