using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A tenant: one employer, keyed by a verified email domain. Provisioned implicitly the first time
/// anyone verifies an address at its domain; the employer is never notified or involved (L2-005).
/// A workspace is the tenancy root and therefore not itself <see cref="ITenantScoped"/>.
/// </summary>
public sealed class Workspace
{
    public Guid Id { get; set; }

    /// <summary>The domain the workspace is keyed to (e.g. <c>northwind.example</c>). The domain itself is not secret.</summary>
    public string EmailDomain { get; set; } = string.Empty;

    /// <summary>IANA timezone used as the default for groups created in this workspace.</summary>
    public string DefaultTimezone { get; set; } = string.Empty;

    public Instant CreatedOnUtc { get; set; }
}
