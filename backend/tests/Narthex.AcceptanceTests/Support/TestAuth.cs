using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Narthex.Application.Abstractions;

namespace Narthex.AcceptanceTests.Support;

/// <summary>
/// Mints valid application JWTs for acceptance tests, signed with the same key/issuer/audience the API host
/// validates against in the Testing environment (appsettings.json Jwt section). Lets a test act as an arbitrary
/// verified user — chosen <c>sub</c>, <c>email</c>, <c>workspace_id</c>, <c>profile_complete</c> — without
/// walking the OTP flow. The claim names are written literally (no inbound/outbound remapping) so they match
/// what the host reads with <c>MapInboundClaims = false</c>.
/// </summary>
public static class TestAuth
{
    /// <summary>The dev/test signing key from appsettings.json — the Testing host validates tokens against it.</summary>
    public const string SigningKey = "dev-only-placeholder-signing-key-resolved-from-key-vault-in-production";

    public const string Issuer = "https://localhost:5001";

    public const string Audience = "narthex-api";

    /// <summary>Builds a bearer <c>Authorization</c> header value for the given identity.</summary>
    public static AuthenticationHeaderValue Bearer(
        Guid userId,
        Guid? workspaceId = null,
        string? email = null,
        bool profileComplete = true) =>
        new("Bearer", Token(userId, workspaceId, email, profileComplete));

    /// <summary>Writes a signed JWT carrying the Narthex claims. A null <paramref name="workspaceId"/> models a
    /// signed-in but not workspace-verified user (no <c>workspace_id</c> claim).</summary>
    public static string Token(
        Guid userId,
        Guid? workspaceId = null,
        string? email = null,
        bool profileComplete = true)
    {
        var claims = new List<Claim>
        {
            new(NarthexClaims.Subject, userId.ToString()),
            new(NarthexClaims.Email, email ?? $"{userId:N}@personal.example"),
            new(NarthexClaims.ProfileComplete, profileComplete ? "true" : "false"),
        };

        if (workspaceId is not null)
        {
            claims.Add(new Claim(NarthexClaims.WorkspaceId, workspaceId.Value.ToString()));
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(60),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
