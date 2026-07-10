using Microsoft.Extensions.Configuration;
using Narthex.Application.Invitations;

namespace Narthex.Infrastructure.Invitations;

/// <summary>
/// Builds the shareable invite URL as <c>{Invite:BaseUrl}/invite/{token}</c>, matching the SPA's
/// <c>/invite/:token</c> route. The base address comes from configuration (Key Vault in production), defaulting
/// to the local SPA origin for dev.
/// </summary>
public sealed class InviteUrlFactory : IInviteUrlFactory
{
    private const string DefaultBaseUrl = "http://localhost:4200";

    private readonly string _baseUrl;

    public InviteUrlFactory(IConfiguration configuration)
    {
        _baseUrl = (configuration["Invite:BaseUrl"] ?? DefaultBaseUrl).TrimEnd('/');
    }

    public string Create(string token) => $"{_baseUrl}/invite/{token}";
}
