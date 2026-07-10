using System.Text.Json;

namespace Narthex.Api.Contracts;

/// <summary>
/// Body for <c>POST /api/groups</c>. <see cref="FirstGathering"/> is accepted as opaque JSON so the frozen
/// contract's optional field round-trips, but this vertical does not compose it — the gatherings vertical wires
/// first-gathering creation (L2-007 c2). Fields are nullable so field-level validation is done by the command's
/// FluentValidation rules (producing the frozen error envelope), not by framework model-state.
/// </summary>
public sealed record CreateGroupRequest(string? Name, string? Timezone, JsonElement? FirstGathering);
