# Narthex — Product Requirements Document

**Version:** 0.1 (Draft)
**Date:** July 9, 2026
**Status:** For review

---

## 1. Summary

Narthex is a multi-tenant platform for Christian groups that meet inside workplaces. It gives a small group of believers at a single company the tooling to gather regularly — most commonly for morning prayer — without depending on employer infrastructure, employer permission, or employer visibility.

The narthex is the entry space of a church: the threshold between the street and the sanctuary. A workplace faith group occupies the same liminal position. It is not a church. It is a real gathering, held in a building that belongs to someone else.

**The one-sentence version:** a group steward creates a group scoped to their workplace, sets a recurring morning prayer gathering, and members show up.

---

## 2. Problem

Christians who want to gather with colleagues currently improvise across tools that were not built for it:

- **Recurring calendar invites** on the corporate Exchange/Google tenant. Participation is legible to IT, to HR, and to anyone who opens a colleague's calendar. Adding a member means adding them to a corporate meeting.
- **WhatsApp or Signal groups.** Good for privacy, bad for structure. No recurrence, no attendance, no continuity when the organizer leaves the company. Prayer requests scroll away.
- **Church-oriented apps** (Planning Center, Subsplash, Church Center). Built around a congregation with staff, budgets, and a physical campus. A five-person group that meets Tuesdays at 7:40am in a booked conference room is not a congregation.

None of these hold the specific shape of the problem: a **small, self-organized, employer-adjacent, privacy-sensitive, recurring** gathering.

### 2.1 Why this is hard

The obvious build — "Slack for workplace faith groups, tenant per company" — is wrong in a way that is not obvious until it fails. The failure mode is that the product accretes an employer-facing surface. An admin console appears. Corporate SSO gets added because it's easier. Then a DEI lead asks for a participation report, or a member in a jurisdiction with less protection for religious expression discovers their attendance is queryable, and the product has become a liability to the people it was built to serve.

**Design constraint that follows:** the workplace is the *tenancy boundary*, not the *tenant administrator*. Narthex is member-owned software that happens to be scoped by employer. The employer has no account, no console, no export, and no relationship with Narthex.

---

## 3. Goals & Non-Goals

### Goals

| # | Goal | Success looks like |
|---|---|---|
| G1 | A steward can create a group and run a recurring gathering in under 5 minutes | Time-to-first-scheduled-gathering p50 < 5 min |
| G2 | Members reliably show up to recurring gatherings | 4-week gathering attendance rate ≥ 55% of RSVPs |
| G3 | Groups survive the departure of their founder | ≥ 70% of groups whose founding steward leaves are still active 90 days later |
| G4 | Participation is not legible to the employer | Zero employer-facing surfaces shipped; no corporate SSO |
| G5 | Prayer requests are shared with intent, not by accident | Sensitivity level is a required field; no default-public |

### Non-Goals (v1)

- **Video hosting.** Narthex links out to Teams, Meet, Zoom. It does not carry media.
- **Giving, tithing, or payments** of any kind.
- **Employer/HR administration.** No org console, no rosters delivered to anyone, no analytics for management. Ever.
- **Corporate SSO.** Explicitly out of scope. See §7.2.
- **Cross-tenant social graph.** No global directory of who prays where. Discovery of *other* groups at your own workplace is in scope; discovery of individuals across workplaces is not.
- **Content library / sermon streaming.** Link out; don't host.
- **Measuring spiritual outcomes.** The product measures attendance and retention. It does not score anyone's walk.

---

## 4. Personas

**Marcus — the Steward.** Senior engineer, twelve years at the company. Has wanted a prayer group for three years and finally started one. He is not a pastor and does not want to be. He wants to send one link, have seven people know when and where, and not chase anyone. He will leave the company in two years and wants the group to outlive him.

**Priya — the Member.** Two years in, mid-career. Believes; does not advertise it at work. Will attend if the meeting is on her phone and not her Outlook calendar. Will not join anything that requires her to authenticate with her corporate account. Has a prayer request about her father's health that she wants seven people to see and zero managers to see.

**Daniel — the Quiet One.** Joined via a colleague's invite link. Attends about half the time. Reads prayer requests, rarely posts. He is the median user. The product must be valuable to him without demanding anything from him.

**There is no fourth persona.** Any persona whose job title contains "HR," "Compliance," or "People Operations" is out of scope by design.

---

## 5. Tenancy Model

### 5.1 Concepts

```
Workspace  (tenant)   — one employer. Keyed by verified email domain(s).
  └── Group           — one gathering community. A workspace may hold several.
        ├── Membership — a user's belonging to a group, with a role.
        └── Gathering  — a recurring meeting. "Lauds" is the morning archetype.
```

A **Workspace** is provisioned implicitly. The first person to verify an `@northwind.example` address and create a group brings the `northwind.example` workspace into existence. No one from Northwind Aerospace is notified, invoiced, or asked.

Workspaces are **discovery scopes**, not permission scopes. Their only functions:

1. Let a member find other groups at their own employer.
2. Prevent someone at Company A from discovering groups at Company B.

They confer no administrative rights on anyone.

### 5.2 Verification & the email problem

To join a workspace, a user proves control of an address at its domain via one-time code. Then:

- Store `WorkspaceId` (derived from domain — the domain itself is not secret).
- Store a **salted hash** of the full address, used only to prevent duplicate accounts and to re-verify.
- **Do not store the plaintext work address.** Do not use it for notification delivery.

Notifications go to a **separate personal address or push token** supplied by the user. The work address is a key, not a channel. Sending a prayer-request digest to `priya@company.com` routes it through corporate mail servers and defeats the entire premise.

This is the single most important line in this document.

### 5.3 Group visibility

| Level | Behavior |
|---|---|
| `Discoverable` | Listed to verified members of the workspace. Name and meeting time visible; membership and content are not. |
| `Unlisted` | Reachable by invite link only. Does not appear in workspace listings. |

Default is `Unlisted`. Making a group `Discoverable` is a deliberate act by a steward.

---

## 6. Core Features

### 6.1 Group Creation

Steward supplies: group name, timezone, visibility, and (optionally) a first gathering. Creation yields a rotating invite link. The creator receives the `Steward` role.

**Roles:**

- `Steward` — schedules gatherings, manages membership, promotes other stewards. A group may have many. **A group must have at least one**; the last steward cannot leave without promoting a successor. This is what makes G3 achievable.
- `Member` — attends, RSVPs, posts requests.

No other roles. Resist the org chart.

### 6.2 Lauds — Recurring Gatherings

The headline feature. *Lauds* is the traditional dawn office of prayer; the name is used in-product for the morning archetype, though the machinery serves any cadence.

**Creation form:**

| Field | Notes |
|---|---|
| Title | Defaults to "Morning Prayer" |
| Recurrence | RFC 5545 `RRULE`. Presets: *Every weekday*, *Mon/Wed/Fri*, *Weekly on…*, *Custom* |
| Start time | **Local wall-clock time** (e.g. 07:40) |
| Timezone | IANA identifier (e.g. `America/Toronto`), defaults from group |
| Duration | Minutes |
| Location type | `InPerson` \| `Virtual` \| `Hybrid` |
| Room / place | Free text ("Boardroom 4C", "the quiet room by the stairs") |
| Meeting URL | For `Virtual` / `Hybrid` |

**Occurrence materialization.** Do not compute occurrences on read. A background job materializes `GatheringOccurrence` rows 90 days forward, idempotently, on a rolling window. This gives each occurrence stable identity so that RSVPs, cancellations ("no prayer Monday, I'm travelling"), and notes attach to *a specific morning* rather than to a recurrence rule.

**DST is the trap.** Store local time + IANA zone; resolve to UTC **per occurrence** at materialization. A 7:40am gathering must remain 7:40am on the far side of the March transition. Never store a UTC time-of-day and reconstruct. Never use fixed offsets. Test explicitly against the spring-forward and fall-back boundaries in `America/Toronto`, and against the ambiguous 01:30 repeated hour.

**RSVP.** Three states: `Attending`, `Not attending`, `No response`. Deliberately no `Maybe` — it degrades the signal and everyone picks it.

**Reminders.** Push and/or email at T-12h and T-15m, member-configurable, defaulting to T-15m only. A 7:40am gathering with a 7:00pm reminder the night before is noise. A reminder as you're parking the car is not.

**Presence.** During the occurrence window, SignalR drives a live "who's here" indicator. For hybrid groups this is the difference between three people awkwardly waiting and three people starting. This is the strongest argument in the product for a real-time transport.

### 6.3 Prayer Requests

The most sensitive data in the system. Treat it accordingly.

**Sensitivity is a required field at authoring time.** There is no default. The author must choose:

| Level | Visible to |
|---|---|
| `Group` | All members of the group |
| `Stewards` | Stewards only |
| `Anonymous` | All members; author identity stored but never rendered, and not exposed via API |

**Expiry.** Every request carries an `ExpiresAt`, defaulting to 30 days, after which the body is deleted (not soft-deleted — the row is purged and only an anonymous "a request was prayed for N times" aggregate survives, if even that). A prayer request about a marriage should not be sitting in a database in 2031.

**"I prayed for this."** A single, non-reversible acknowledgment. It renders as a count, not as a list of names. Do not build reactions. Do not build threaded comments. The failure mode of a comment thread on a prayer request about a miscarriage is severe and entirely foreseeable.

### 6.4 Announcements

Steward-authored, group-scoped, chronological. Deliberately thin.

---

## 7. Technical Design

### 7.1 Stack

| Layer | Choice |
|---|---|
| Backend | .NET 9, Clean Architecture, CQRS via MediatR |
| Persistence | PostgreSQL (Azure Database for PostgreSQL Flexible Server), EF Core |
| Real-time | SignalR, backplane on Azure Cache for Redis |
| Background jobs | Hosted service + Quartz.NET for occurrence materialization and reminder dispatch |
| Frontend | Angular 19, standalone components, signals |
| Identity | Microsoft Entra External ID (email OTP flow) |
| Hosting | Azure Container Apps; Key Vault for secrets; managed identity throughout |

### 7.2 Identity — and why not SSO

Entra External ID with **email one-time-passcode** as the sole primary flow. Optionally, social IdP (Google/Apple) for a personal account.

**Corporate SSO is a rejected design.** Federating to the employer's Entra tenant means every authentication to Narthex generates a sign-in log entry in the employer's tenant, attributable to a named application. Global admins at that employer can enumerate exactly who signs in to the Christian prayer app and how often. This is precisely the disclosure the product exists to prevent, and it would be delivered by the very feature enterprise buyers ask for first. There is no enterprise buyer. There is Priya.

Work-address verification via OTP is deliberately weaker than SSO and deliberately more private. The threat model accepts that a departed employee may retain group access until a steward removes them. That is a smaller harm than the alternative.

### 7.3 Multi-tenancy

**Shared database, shared schema, discriminator column.** Every tenant-scoped entity carries `WorkspaceId`.

Enforcement is layered, because a single layer will eventually be bypassed:

1. **EF Core global query filter** on `WorkspaceId`, resolved from an `ITenantContext` populated per-request from the validated access token — never from a header, route parameter, or request body.
2. **PostgreSQL Row-Level Security** as backstop. Set `app.workspace_id` per connection; RLS policies enforce it in the database. A query that forgets the filter returns zero rows rather than another company's prayer requests.
3. **Integration test that asserts leakage is impossible.** For each aggregate root, seed two workspaces and assert that a query authenticated as Workspace A returns nothing belonging to Workspace B. Run it in CI. Fail the build.

Rejected: database-per-tenant. Workspaces are created implicitly by any user with a work email; provisioning a database per employer domain is operationally unbounded and financially absurd for a group of six.

**SignalR hub authorization** groups connections as `workspace:{id}:group:{id}` and joins are authorized against membership on connect — not on subscribe. This is a commonly missed vector.

### 7.4 Data Model (abridged)

```csharp
Workspace(Id, EmailDomain, DefaultTimezone, CreatedOnUtc)

User(Id, IdentityProviderSubject, DisplayName, NotificationEmail,
     Timezone, CreatedOnUtc)

WorkspaceMembership(Id, WorkspaceId, UserId, WorkAddressHash,
                    VerifiedOnUtc)

Group(Id, WorkspaceId, Name, Timezone, Visibility, CreatedByUserId,
      CreatedOnUtc)

GroupMembership(Id, GroupId, UserId, Role, JoinedOnUtc, Status)
     // invariant: count(Role == Steward && Status == Active) >= 1

Gathering(Id, GroupId, Title, Rrule, StartTimeLocal, DurationMinutes,
          Timezone, LocationType, Room, MeetingUrl, IsActive)

GatheringOccurrence(Id, GatheringId, OccursOnUtc, LocalDate, Status,
                    CancellationNote)
     // unique (GatheringId, OccursOnUtc)

Rsvp(OccurrenceId, UserId, Response, RespondedOnUtc)

PrayerRequest(Id, GroupId, AuthorUserId, Body, Sensitivity,
              CreatedOnUtc, ExpiresOnUtc)

PrayerAcknowledgment(PrayerRequestId, UserId, AcknowledgedOnUtc)

AuditEvent(Id, WorkspaceId, ActorUserId, EventType, OccurredOnUtc)
     // membership and role changes only; never content access
```

Note the last line. An audit log of *who read which prayer request* would be a surveillance artifact. Log authority changes; do not log reading.

### 7.5 API surface (representative)

```
POST   /api/workspaces/verify              { email }        → OTP sent
POST   /api/workspaces/verify/confirm      { code }         → workspace membership
GET    /api/workspaces/me/groups                            → discoverable + joined
POST   /api/groups                                          → create (becomes Steward)
POST   /api/groups/{id}/invitations                         → rotating link
POST   /api/groups/{id}/gatherings                          → create recurrence
GET    /api/groups/{id}/occurrences?from=&to=               → materialized instances
PUT    /api/occurrences/{id}/rsvp           { response }
POST   /api/occurrences/{id}/cancel         { note }        → Steward only
POST   /api/groups/{id}/requests            { body, sensitivity, expiresOnUtc }
POST   /api/requests/{id}/acknowledge
```

Hub: `/hubs/gathering` — `OccurrenceStarted`, `PresenceChanged`, `OccurrenceCancelled`.

---

## 8. Privacy, Legal, Compliance

- **PIPEDA** (Canada) applies. Religious belief is sensitive personal information; participation in this platform is a disclosure of it. Consent must be express and purpose-limited.
- **GDPR Art. 9** classifies religious belief as a special category. If a single user is in the EU, lawful basis is *explicit consent*, and Art. 17 erasure must be honoured end-to-end — including the prayer-request purge job.
- **Data residency:** Canada Central primary. Do not casually replicate to a US region.
- **Encryption:** TLS 1.3 in transit; `PrayerRequest.Body` encrypted at rest with a key in Key Vault, distinct from the database TDE key. Compromise of a database backup should not yield readable requests.
- **Subpoena posture:** document, before launch, what Narthex can and cannot produce under legal compulsion. Design so the honest answer is "very little." An employer's counsel will not be the only party who asks.
- **Accessibility:** WCAG 2.2 AA. Non-negotiable, not a phase-2 item.

---

## 9. Milestones

**M0 — Threshold (4 weeks).** OTP verification, implicit workspace provisioning, group creation, invite links, roles, last-steward invariant.

**M1 — Lauds (4 weeks).** Recurrence authoring, occurrence materialization with DST correctness, RSVP, T-15m reminders, cancellation with note. *This is the milestone that makes the product real.* Ship to three pilot groups.

**M2 — Requests (3 weeks).** Prayer requests with mandatory sensitivity, acknowledgment counts, expiry purge job. Encryption at rest.

**M3 — Presence (2 weeks).** SignalR live presence during the occurrence window. Hybrid-group polish.

**M4 — Discovery (2 weeks).** Workspace-scoped group listing for `Discoverable` groups. Multi-group membership.

Pilot candidate: a single Toronto workplace group, ideally not your own, so that the feedback is honest.

---

## 10. Metrics

| Metric | Target | Why |
|---|---|---|
| Time to first scheduled gathering | p50 < 5 min | G1 |
| 4-week attendance rate (attended / RSVP'd) | ≥ 55% | G2 |
| Group survival past founder departure | ≥ 70% at 90 days | G3 |
| Requests authored per active member per month | *tracked, untargeted* | A target here would create pressure to perform vulnerability |

**Explicitly not measured:** anything resembling spiritual formation, devotion, or growth. The product cannot see those and should not pretend to.

---

## 11. Open Questions

1. **Departed employees.** OTP verification cannot detect that Priya has changed jobs. Do we re-verify annually? Do we accept indefinite access until a steward acts? Annual re-verification is the safer default but will silently evict anyone who has left — which may be the correct outcome, or may sever a real relationship.
2. **The founder-leaves problem, harder version.** G3 depends on succession, but the last-steward invariant only prevents *voluntary* departure. What happens when a sole steward simply stops logging in? Proposal: after 60 days of steward inactivity, the longest-tenured active member is offered promotion. Needs thought.
3. **Cross-workspace gatherings.** Two believers at different companies in the same building. Real scenario; violates the tenancy model cleanly. Defer, but note that deferring is a choice.
4. **Naming the archetype.** *Lauds* is precise and beautiful and will be unfamiliar to most Protestants, who are most of the audience. Is "Morning Prayer" the label and *Lauds* the internal name? Test it.
5. **Denominational assumptions.** "Prayer request" is broadly held. "Sensitivity level" is not. Watch for places where the data model has quietly assumed a particular tradition's practice.
6. **Does this need to be a business?** A platform that refuses enterprise buyers, refuses payments, and stores as little as possible has no obvious revenue. This may be correct. Decide deliberately rather than discovering it in month nine.

---

*"For where two or three gather in my name, there am I with them." — Matthew 18:20*
