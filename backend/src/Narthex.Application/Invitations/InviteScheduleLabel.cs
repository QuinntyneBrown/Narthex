using System.Globalization;
using NodaTime;

namespace Narthex.Application.Invitations;

/// <summary>
/// Renders the schedule label shown on the invite preview. It uses only the gathering's title and local start
/// time — never room, meeting URL, or any other content (L2-009 c1). Until the gatherings vertical creates a
/// gathering, groups have none, so this falls back to a generic label that reveals nothing.
/// </summary>
internal static class InviteScheduleLabel
{
    public const string Pending = "Schedule to be announced";

    public static string Format(InvitePreviewData data)
    {
        if (data.GatheringTitle is null || data.StartTimeLocal is null)
        {
            return Pending;
        }

        var time = data.StartTimeLocal.Value;
        var clockTime = new DateTime(1, 1, 1, time.Hour, time.Minute, 0, DateTimeKind.Unspecified);
        return $"{data.GatheringTitle} · {clockTime.ToString("h:mm tt", CultureInfo.InvariantCulture)}";
    }
}
