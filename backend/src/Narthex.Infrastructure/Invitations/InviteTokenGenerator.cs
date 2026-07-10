using System.Security.Cryptography;
using System.Text;
using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Invitations;

/// <summary>
/// Generates invite tokens with 256 bits of cryptographic entropy (well past the 128-bit floor, L2-008 c1),
/// URL-safe base64 without padding. Only a SHA-256 hash of the token is ever stored, so the database never holds
/// the bearer secret; a presented token is matched by hashing it the same way and comparing.
/// </summary>
public sealed class InviteTokenGenerator : IInviteTokenGenerator
{
    private const int TokenBytes = 32;

    public string Generate()
    {
        var bytes = RandomNumberGenerator.GetBytes(TokenBytes);
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public string Hash(string token)
    {
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(digest).ToLowerInvariant();
    }
}
