namespace Narthex.Application.Abstractions;

/// <summary>
/// Creates a database context bound to the BYPASSRLS <c>narthex_system</c> connection, for the two paths that
/// legitimately operate across workspaces: the background jobs (occurrence materialization, reminder dispatch)
/// and the anonymous invite-preview read. RLS is bypassed on this connection, but the EF global query filter
/// still applies — so a genuinely cross-workspace read must call <c>IgnoreQueryFilters()</c>, and a write must
/// set <c>WorkspaceId</c> explicitly (the tenant write-stamping interceptor is not attached here). The caller
/// owns the returned context and must dispose it.
/// </summary>
public interface ISystemDbContextFactory
{
    IAppDbContext CreateDbContext();
}
