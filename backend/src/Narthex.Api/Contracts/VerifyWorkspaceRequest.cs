namespace Narthex.Api.Contracts;

/// <summary>Body of POST /api/workspaces/verify.</summary>
public sealed record VerifyWorkspaceRequest(string WorkEmail);
