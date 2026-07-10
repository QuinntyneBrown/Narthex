namespace Narthex.AcceptanceTests.Support;

/// <summary>
/// Test-local mirrors of the frozen response shapes in <c>docs/api-contract.md</c>. Defining them in the test
/// project (rather than deserializing production types) keeps the acceptance tests compiling before the
/// vertical is implemented (true ATDD red) and pins the wire contract independently of the implementation.
/// Deserialized case-insensitively from camelCase JSON.
/// </summary>
public sealed record GroupSummaryResponse(
    Guid GroupId,
    string Name,
    string Timezone,
    string Role,
    NextOccurrenceResponse? NextOccurrence);

public sealed record NextOccurrenceResponse(Guid OccurrenceId, DateTimeOffset StartsAtUtc, string LocalLabel);

public sealed record GroupCreatedResponse(
    Guid GroupId,
    string Name,
    string Timezone,
    string InviteUrl,
    object? FirstGathering);

public sealed record GroupOverviewResponse(
    Guid GroupId,
    string Name,
    string Timezone,
    string Role,
    NextOccurrenceResponse? NextOccurrence,
    int AttendingCount,
    RecentCancellationResponse? RecentCancellation);

public sealed record RecentCancellationResponse(string LocalLabel, string Note);

public sealed record InvitePreviewResponse(string GroupName, string ScheduleLabel);

public sealed record MemberResponse(Guid UserId, string DisplayName, string Role, DateTimeOffset JoinedOnUtc, bool IsSelf);

public sealed record InviteUrlResponse(string Url);

public sealed record AcceptResponse(Guid GroupId);

public sealed record ErrorResponse(string CorrelationId, string Message);

public sealed record ValidationErrorResponse(
    string CorrelationId,
    string Message,
    Dictionary<string, string[]> Errors);
