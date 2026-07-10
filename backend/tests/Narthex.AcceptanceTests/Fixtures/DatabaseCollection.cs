using Xunit;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Shares one <see cref="PostgresFixture"/> (and therefore one container) across all database-backed tests.
/// </summary>
[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres";
}
