using NodaTime;

namespace Narthex.Application.Groups;

/// <summary>
/// IANA timezone helpers backed by NodaTime's tz database, so timezone validation and local-time formatting use
/// one authority (L2-034: invalid IANA ids are rejected server-side).
/// </summary>
internal static class IanaTimezone
{
    public static bool IsValid(string? id) =>
        !string.IsNullOrWhiteSpace(id) && DateTimeZoneProviders.Tzdb.GetZoneOrNull(id) is not null;

    public static DateTimeZone Resolve(string? id) =>
        (id is null ? null : DateTimeZoneProviders.Tzdb.GetZoneOrNull(id)) ?? DateTimeZone.Utc;
}
