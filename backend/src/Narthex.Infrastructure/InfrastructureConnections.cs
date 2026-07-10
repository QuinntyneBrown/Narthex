namespace Narthex.Infrastructure;

/// <summary>
/// Named connection strings, one per database role. The role split is what makes RLS real: PostgreSQL table
/// owners bypass RLS, so the runtime must connect as a non-owner, non-BYPASSRLS role (L2-024).
/// </summary>
public static class InfrastructureConnections
{
    /// <summary>
    /// Runtime role (<c>narthex_app</c>): NOSUPERUSER, NOBYPASSRLS, owns nothing. Every ordinary request runs
    /// under this connection so row-level security genuinely confines it to its workspace.
    /// </summary>
    public const string Runtime = "Narthex";

    /// <summary>
    /// System role (<c>narthex_system</c>): BYPASSRLS, reserved for background jobs (materialization, reminders)
    /// and the anonymous invite-preview read — the two paths that legitimately operate across workspaces and
    /// would otherwise see zero rows under RLS. Used ONLY via this connection, never for request handling.
    /// The DbContext plumbing that consumes it arrives with the jobs in weeks 2-3.
    /// </summary>
    public const string System = "NarthexSystem";
}
