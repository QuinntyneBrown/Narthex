using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Identity;

/// <summary>
/// HMAC-SHA256 keyed hash with a secret pepper from configuration (<c>Security:HashKey</c>; from Key Vault in
/// production). Deterministic, so equal inputs hash equally for duplicate detection and lookups, while a
/// database leak alone does not permit recovering the plaintext (L2-006, L2-033).
/// </summary>
internal sealed class HmacSecretHasher : ISecretHasher
{
    private readonly byte[] _key;

    public HmacSecretHasher(IConfiguration configuration)
    {
        var key = configuration["Security:HashKey"]
            ?? throw new InvalidOperationException("Security:HashKey is not configured.");
        _key = Encoding.UTF8.GetBytes(key);
    }

    public string Hash(string value)
    {
        using var hmac = new HMACSHA256(_key);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash);
    }
}
