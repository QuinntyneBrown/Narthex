using MediatR;

namespace Narthex.Application.Groups;

/// <summary>
/// Creates a group in the caller's workspace (contract route 9). The first-gathering composition is deliberately
/// not part of this command — the gatherings vertical owns wiring it — so only name and timezone flow here.
/// </summary>
public sealed record CreateGroupCommand(string Name, string Timezone) : IRequest<GroupCreated>;
