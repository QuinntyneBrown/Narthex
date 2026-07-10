// Traces to: L2-023
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Narthex.Application.Abstractions;
using Narthex.Domain;
using Narthex.Infrastructure.Persistence;
using Xunit;

namespace Narthex.UnitTests.Model;

/// <summary>
/// Reflection over the EF model asserting that tenant isolation cannot be silently opted out of: every entity
/// implementing <see cref="ITenantScoped"/> is mapped, carries a WorkspaceId property, and has a global query
/// filter; and no non-tenant entity carries one. These assertions build the model in memory and never touch a
/// database, so they run in every environment (L2-023).
/// </summary>
public sealed class TenantModelConventionTests
{
    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=narthex;Username=postgres;Password=postgres", o => o.UseNodaTime())
            .Options;

        using var context = new AppDbContext(options, new StubTenantContext());
        return context.Model;
    }

    [Fact]
    public void Every_domain_tenant_scoped_type_is_mapped_with_workspace_id_and_query_filter()
    {
        var model = BuildModel();

        var domainTenantTypes = typeof(ITenantScoped).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ITenantScoped).IsAssignableFrom(t))
            .ToList();

        Assert.NotEmpty(domainTenantTypes);

        foreach (var type in domainTenantTypes)
        {
            var entityType = model.FindEntityType(type);
            Assert.True(entityType is not null, $"{type.Name} implements ITenantScoped but is not mapped.");
            Assert.True(
                entityType!.FindProperty(nameof(ITenantScoped.WorkspaceId)) is not null,
                $"{type.Name} is missing a WorkspaceId property.");
            Assert.True(
                entityType.GetQueryFilter() is not null,
                $"{type.Name} is tenant-scoped but has no global query filter.");
        }
    }

    [Fact]
    public void Every_mapped_entity_that_is_tenant_scoped_has_a_query_filter()
    {
        var model = BuildModel();

        foreach (var entityType in model.GetEntityTypes())
        {
            var isTenantScoped = typeof(ITenantScoped).IsAssignableFrom(entityType.ClrType);
            if (isTenantScoped)
            {
                Assert.True(
                    entityType.GetQueryFilter() is not null,
                    $"{entityType.ClrType.Name} is tenant-scoped but has no global query filter.");
            }
            else
            {
                Assert.True(
                    entityType.GetQueryFilter() is null,
                    $"{entityType.ClrType.Name} is not tenant-scoped but carries a query filter.");
            }
        }
    }

    private sealed class StubTenantContext : ITenantContext
    {
        public Guid? WorkspaceId => Guid.Parse("11111111-1111-1111-1111-111111111111");

        public bool IsResolved => true;

        public void SetWorkspace(Guid workspaceId)
        {
        }
    }
}
