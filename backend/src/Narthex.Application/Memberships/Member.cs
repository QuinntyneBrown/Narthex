namespace Narthex.Application.Memberships;

/// <summary>
/// A group member as seen by another member (contract route 15): identity, display name, role, join date, and
/// whether this row is the caller. No email or work address is ever exposed.
/// </summary>
public sealed record Member(Guid UserId, string DisplayName, string Role, DateTimeOffset JoinedOnUtc, bool IsSelf);
