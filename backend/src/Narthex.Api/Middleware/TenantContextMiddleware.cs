using Narthex.Application.Abstractions;

namespace Narthex.Api.Middleware;

/// <summary>
/// Populates <see cref="ITenantContext"/> from the validated token's <c>workspace_id</c> claim, and from
/// nowhere else — never a header, route parameter, query string, or request body (L2-022). Runs after
/// authentication so the claim is trustworthy; unauthenticated requests leave the tenant context unresolved.
/// </summary>
public sealed class TenantContextMiddleware
{
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var claim = context.User.FindFirst(NarthexClaims.WorkspaceId)?.Value;
            if (Guid.TryParse(claim, out var workspaceId))
            {
                tenantContext.SetWorkspace(workspaceId);
            }
        }

        await _next(context);
    }
}
