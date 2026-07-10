using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Sets <c>app.workspace_id</c> on each connection as it is opened, so PostgreSQL row-level security enforces
/// tenant isolation as a backstop to the EF query filter (L2-024).
///
/// It runs on <see cref="DbConnectionInterceptor.ConnectionOpened"/> (not inside a transaction): EF does not
/// wrap reads in a transaction, and <c>SET LOCAL</c> is a silent no-op outside one — under FORCE RLS that
/// would make every plain read return zero rows. Instead it issues a session-scoped
/// <c>set_config('app.workspace_id', @wid, false)</c>. Because every open re-sets the value for the current
/// tenant, a pooled physical connection cannot serve a query under the wrong workspace; and when a connection
/// is returned to the pool Npgsql's reset (<c>RESET ALL</c>) clears the setting, so an unauthenticated request
/// (no tenant context, nothing set here) sees zero rows rather than a prior tenant's data. The value is
/// parameterized, so it cannot break out of the statement.
/// </summary>
public sealed class WorkspaceSessionInterceptor : DbConnectionInterceptor
{
    private const string SetWorkspaceSql = "SELECT set_config('app.workspace_id', @workspace_id, false)";

    private readonly ITenantContext _tenantContext;

    public WorkspaceSessionInterceptor(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        ApplyWorkspaceSetting(connection);
        base.ConnectionOpened(connection, eventData);
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await ApplyWorkspaceSettingAsync(connection, cancellationToken).ConfigureAwait(false);
        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken).ConfigureAwait(false);
    }

    private void ApplyWorkspaceSetting(DbConnection connection)
    {
        // No tenant context: leave the setting untouched. Npgsql's pool reset has cleared any prior value, so
        // the connection carries no workspace and RLS yields zero rows.
        if (!_tenantContext.WorkspaceId.HasValue)
        {
            return;
        }

        using var command = CreateSetCommand(connection, _tenantContext.WorkspaceId.Value);
        command.ExecuteNonQuery();
    }

    private async Task ApplyWorkspaceSettingAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        if (!_tenantContext.WorkspaceId.HasValue)
        {
            return;
        }

        var command = CreateSetCommand(connection, _tenantContext.WorkspaceId.Value);
        await using (command.ConfigureAwait(false))
        {
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static DbCommand CreateSetCommand(DbConnection connection, Guid workspaceId)
    {
        var command = connection.CreateCommand();
        command.CommandText = SetWorkspaceSql;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "workspace_id";
        parameter.Value = workspaceId.ToString();
        command.Parameters.Add(parameter);

        return command;
    }
}
