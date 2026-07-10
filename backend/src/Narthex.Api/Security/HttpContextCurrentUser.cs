using Narthex.Application.Abstractions;

namespace Narthex.Api.Security;

/// <summary>
/// Resolves <see cref="ICurrentUser"/> from the validated token on the current <see cref="HttpContext"/>.
/// </summary>
public sealed class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var subject = _httpContextAccessor.HttpContext?.User.FindFirst(NarthexClaims.Subject)?.Value;
            return Guid.TryParse(subject, out var userId) ? userId : null;
        }
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
