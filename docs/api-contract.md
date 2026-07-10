# Narthex MVP — API Contract (v1.1, FROZEN)

Authoritative contract between backend and frontend workstreams. Changes require agreement from both sides and a version note here. Routes derive from PRD §7.5 adapted to backend-issued OTP + JWT (see `docs/implementation-plan.md`, decision 1).

**v1.1** — added route 12b (steward-only GET of the current invite URL, no side effects): the group-settings and members mocks display the active link with a copy action, and v1 only exposed rotation, forcing a destructive "rotate to reveal."

## Conventions

- Base path `/api`, JSON bodies, `Authorization: Bearer <jwt>`.
- **Auth levels**: `anon` (no token), `user` (valid token), `verified` (token with `workspace_id` claim), `member`/`steward` (active group membership / Steward role, enforced server-side per L2-032).
- **JWT claims**: `sub` (user id), `email` (personal sign-in address), `profile_complete` (bool), `workspace_id` (GUID; present only after workplace verification). Access token lifetime 60 min.
- **Error envelope** (all non-2xx): `{ "correlationId": string, "message": string }`. Validation failures: 400 with `{ "correlationId", "message", "errors": { "<field>": [string] } }`.
- **Non-leaky 404** (L2-035): nonexistent, cross-workspace, and forbidden resources all return the identical `404 { message: "This page isn't available." }`.
- OTP endpoints return **202 with an empty body regardless of account existence** (L2-033 AC5). Rate-limited responses are `429` with `Retry-After`.

## Routes

| # | Method & path | Auth | Request body | 2xx response | Traces to |
|---|---|---|---|---|---|
| 1 | POST `/api/auth/otp` | anon | `{ email }` | 202 empty | L2-001, L2-033 |
| 2 | POST `/api/auth/otp/confirm` | anon | `{ email, code }` | 200 `AuthResult` | L2-001 |
| 3 | GET `/api/users/me` | user | — | 200 `UserProfile` | L2-003 |
| 4 | POST `/api/users/me/profile` | user | `{ displayName, notificationEmail, timezone, consentAccepted: true, consentVersion }` | 200 `AuthResult` (re-issued token, `profile_complete=true`) | L2-003, L2-027 |
| 5 | PUT `/api/users/me` | user | `{ displayName, notificationEmail, timezone }` | 200 `UserProfile` | L2-003 |
| 6 | POST `/api/workspaces/verify` | user | `{ workEmail }` | 202 empty | L2-004, L2-033 |
| 7 | POST `/api/workspaces/verify/confirm` | user | `{ workEmail, code }` | 200 `AuthResult` (re-issued token with `workspace_id`) | L2-004, L2-005 |
| 8 | GET `/api/workspaces/me/groups` | verified | — | 200 `GroupSummary[]` (joined groups only) | L2-007, D6 |
| 9 | POST `/api/groups` | verified | `CreateGroupRequest` | 201 `GroupCreated` | L2-007 |
| 10 | GET `/api/groups/{groupId}` | member | — | 200 `GroupOverview` | L2-017 |
| 11 | PUT `/api/groups/{groupId}` | steward | `{ name, timezone }` | 200 `GroupSummary` | L2-007 |
| 12 | POST `/api/groups/{groupId}/invitations` | steward | — (rotates) | 201 `{ url }` | L2-008 |
| 12b | GET `/api/groups/{groupId}/invitations/current` | steward | — | 200 `{ url }` (active link, no side effects) | L2-008 |
| 13 | GET `/api/invitations/{token}` | anon | — | 200 `InvitePreview` / non-leaky 404 | L2-009 |
| 14 | POST `/api/invitations/{token}/accept` | verified | — | 200 `{ groupId }` (idempotent for existing members) | L2-009 |
| 15 | GET `/api/groups/{groupId}/members` | member | — | 200 `Member[]` | L2-010 |
| 16 | POST `/api/groups/{groupId}/members/{userId}/promote` | steward | — | 204 | L2-011 |
| 17 | DELETE `/api/groups/{groupId}/members/{userId}` | steward | — | 204 | L2-012 |
| 18 | POST `/api/groups/{groupId}/leave` | member | — | 204, or 409 `LastStewardError` | L2-013 |
| 19 | POST `/api/groups/{groupId}/gatherings` | steward | `CreateGatheringRequest` | 201 `Gathering` | L2-014, L2-015 |
| 20 | GET `/api/groups/{groupId}/occurrences?from=&to=` | member | — | 200 `Occurrence[]` (single query, L2-039 AC3) | L2-017 |
| 21 | GET `/api/occurrences/{occurrenceId}` | member | — | 200 `OccurrenceDetail` | L2-017 |
| 22 | PUT `/api/occurrences/{occurrenceId}/rsvp` | member | `{ response: "Attending" \| "NotAttending" }` | 200 `{ response, attendingCount }` | L2-018 |
| 23 | POST `/api/occurrences/{occurrenceId}/cancel` | steward | `{ note }` (required) | 204 | L2-019 |
| 24 | GET `/api/users/me/notification-preferences` | user | — | 200 `NotificationPreferences` | L2-020 |
| 25 | PUT `/api/users/me/notification-preferences` | user | `{ remindT15m, remindT12h }` | 200 same | L2-020 |
| 26 | DELETE `/api/users/me` | user | `{ confirmation: "DELETE" }` | 204, or 409 `LastStewardError` | L2-030 |
| 27 | GET `/health` | anon | — | 200 health report | L2-041 |

No other routes exist. Explicitly absent by design (L2-026): rosters, exports, aggregates, admin/employer endpoints, discovery listings.

## DTO shapes (field lists)

- **AuthResult**: `accessToken`, `profileComplete: bool`, `workspaceVerified: bool`.
- **UserProfile**: `displayName`, `notificationEmail`, `timezone`, `workspaceDomain?`, `workspaceVerifiedOnUtc?` (domain + date only — never a work address, L2-006).
- **CreateGroupRequest**: `name` (1–100 chars), `timezone` (IANA), `firstGathering?: CreateGatheringRequest`.
- **GroupCreated**: `groupId`, `name`, `timezone`, `inviteUrl`, `firstGathering?: Gathering`.
- **GroupSummary**: `groupId`, `name`, `timezone`, `role`, `nextOccurrence?: { occurrenceId, startsAtUtc, localLabel }`.
- **GroupOverview**: `GroupSummary` + `attendingCount`, `recentCancellation?: { localLabel, note }`.
- **InvitePreview**: `groupName`, `scheduleLabel` — nothing else (L2-009 AC1).
- **Member**: `userId`, `displayName`, `role`, `joinedOnUtc`, `isSelf`.
- **CreateGatheringRequest**: `title` (default "Morning Prayer"), `recurrencePreset: "Weekdays" | "MonWedFri" | "WeeklyOn" | "Custom"`, `byDay?` (for WeeklyOn), `rrule?` (for Custom, validated), `firstDate` (ISO date), `startTimeLocal` ("HH:mm"), `timezone` (IANA), `durationMinutes`, `locationType: "InPerson" | "Virtual" | "Hybrid"`, `room?`, `meetingUrl?` (https, required for Virtual/Hybrid).
- **Occurrence**: `occurrenceId`, `gatheringTitle`, `startsAtUtc`, `localDate`, `localTimeLabel`, `timezone`, `status: "Scheduled" | "Cancelled"`, `cancellationNote?`, `locationType`, `room?`, `myResponse: "Attending" | "NotAttending" | "NoResponse"`, `attendingCount`.
- **OccurrenceDetail**: `Occurrence` + `durationMinutes`, `meetingUrl?` (members only), `attending: Member[]`.
- **NotificationPreferences**: `remindT15m: bool` (default true), `remindT12h: bool` (default false).
- **LastStewardError** (409): standard envelope with `message` explaining succession is required first (L2-013/L2-030).

## Frontend dev proxy

`frontend/proxy.conf.json` maps `/api` and `/health` to the local backend. E2E fetches OTP codes from Mailpit's REST API (`http://localhost:8025/api/v1/messages`).
