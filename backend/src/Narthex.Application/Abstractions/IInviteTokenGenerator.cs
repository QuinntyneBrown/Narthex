namespace Narthex.Application.Abstractions;

/// <summary>
/// Produces and hashes invite tokens. Generated tokens carry at least 128 bits of entropy (L2-008 c1); only
/// the hash is persisted, and a presented token is matched by hashing it and comparing.
/// </summary>
public interface IInviteTokenGenerator
{
    /// <summary>Generates a new high-entropy, URL-safe invite token to hand to the inviter.</summary>
    string Generate();

    /// <summary>Computes the stored hash for a token, for both persistence and lookup.</summary>
    string Hash(string token);
}
