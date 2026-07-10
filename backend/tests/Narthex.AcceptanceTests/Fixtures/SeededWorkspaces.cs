namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>Identifiers of the two workspaces (and their one group each) created by <see cref="WorkspaceSeeder"/>.</summary>
public sealed record SeededWorkspaces(Guid WorkspaceA, Guid WorkspaceB, Guid GroupA, Guid GroupB);
