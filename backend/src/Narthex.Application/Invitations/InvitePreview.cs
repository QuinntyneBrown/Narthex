namespace Narthex.Application.Invitations;

/// <summary>
/// The entire anonymous invite preview (contract route 13): the group's name and a schedule label, and nothing
/// else — never members, counts, room, meeting URL, or content (L2-009 c1).
/// </summary>
public sealed record InvitePreview(string GroupName, string ScheduleLabel);
