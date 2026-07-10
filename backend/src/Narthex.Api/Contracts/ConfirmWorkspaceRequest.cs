namespace Narthex.Api.Contracts;

/// <summary>Body of POST /api/workspaces/verify/confirm.</summary>
public sealed record ConfirmWorkspaceRequest(string WorkEmail, string Code);
