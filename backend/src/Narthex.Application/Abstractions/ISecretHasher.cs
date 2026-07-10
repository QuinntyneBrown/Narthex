namespace Narthex.Application.Abstractions;

/// <summary>
/// Deterministic keyed hash (HMAC with a secret pepper) used where a value must be stored or compared without
/// keeping the plaintext: the salted work-address hash for duplicate detection and re-verification (L2-006),
/// and the OTP destination/code hashes (L2-033). Deterministic so equal inputs hash equally for lookups; the
/// secret means a database leak alone does not permit offline recovery.
/// </summary>
public interface ISecretHasher
{
    string Hash(string value);
}
