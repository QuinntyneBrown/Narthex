using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Infrastructure.Identity;

/// <summary>
/// Issues HS256 access tokens with a configurable lifetime (default 60 minutes) carrying sub, email,
/// profile_complete, and — after workspace verification — workspace_id (L2-002, L2-022).
/// </summary>
internal sealed class JwtTokenIssuer : IJwtTokenIssuer
{
    private const int DefaultLifetimeMinutes = 60;

    private readonly IConfiguration _configuration;
    private readonly IClock _clock;

    public JwtTokenIssuer(IConfiguration configuration, IClock clock)
    {
        _configuration = configuration;
        _clock = clock;
    }

    public string IssueAccessToken(User user, Guid? workspaceId)
    {
        var jwt = _configuration.GetSection("Jwt");
        var signingKey = jwt["SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey is not configured.");
        var lifetimeMinutes = int.TryParse(jwt["AccessTokenLifetimeMinutes"], out var minutes)
            ? minutes
            : DefaultLifetimeMinutes;

        var issuedAt = _clock.UtcNow.ToDateTimeUtc();
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(NarthexClaims.Subject, user.Id.ToString()),
            new(NarthexClaims.Email, user.Email),
            new(
                NarthexClaims.ProfileComplete,
                user.OnboardingCompletedOnUtc.HasValue ? "true" : "false",
                ClaimValueTypes.Boolean),
        };

        if (workspaceId.HasValue)
        {
            claims.Add(new Claim(NarthexClaims.WorkspaceId, workspaceId.Value.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            notBefore: issuedAt,
            expires: issuedAt.AddMinutes(lifetimeMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
