namespace Narthex.Api.Contracts;

/// <summary>Body for <c>PUT /api/groups/{groupId}</c>. Nullable so validation is enforced server-side by the command's rules.</summary>
public sealed record UpdateGroupRequest(string? Name, string? Timezone);
