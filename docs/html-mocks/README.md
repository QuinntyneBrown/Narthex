# Narthex HTML mocks — MVP scope

This folder is a static experience map for the **slim MVP** specified in [`../specs/L1.md`](../specs/L1.md) and [`../specs/L2.md`](../specs/L2.md) (PRD milestones M0 Threshold + M1 Lauds of [`../narthex-prd.md`](../narthex-prd.md) v0.1). Open [`index.html`](index.html) directly in a browser; no server, dependency install, build step, or network connection is required.

The catalog contains 34 linked screens:

- 7 identity, onboarding, invite, and workspace screens
- 8 group, gathering, and stewardship screens
- 4 account, notification, and privacy screens
- 8 focused dialogs
- 6 error, empty, connectivity, and lifecycle boards
- 1 annotated product-decision record

## MVP scope

Mocks for deferred features have been **deleted, not hidden**, so the set cannot imply commitments the MVP does not make:

| Removed mock(s) | Feature | Deferred to |
|---|---|---|
| `prayer-requests.html`, `create-prayer-request.html`, `dialog-prayed-confirmation.html` | Prayer requests (PRD §6.3) | Post-MVP (M2) |
| `announcements.html`, `create-announcement.html` | Announcements (PRD §6.4) | Post-MVP |
| `occurrence-live.html`, `state-realtime.html` | Live presence via SignalR (PRD §6.2, §7.3) | Post-MVP (M3) |
| `workspace-groups` discovery section, `discoverable-group-preview.html`, `dialog-change-visibility.html` | Workplace discovery / `Discoverable` visibility (PRD §5.3) | Post-MVP (M4); all MVP groups are `Unlisted` |
| Push-notification rows and lock-screen previews | Push notifications | Post-MVP; MVP reminders are personal email only |
| Google/Apple sign-in buttons | Social IdP sign-in (PRD §7.2) | Post-MVP; email OTP is the sole flow |

Behavior the PRD left open is now decided for the MVP in `docs/specs/L2.md` (D1–D6) and the mocks reflect those decisions: DST-gap times shift forward (D1), ambiguous fall-back times resolve to the earlier instant (D2), reminders go to active members who have not declined (D3), an RSVP cannot be cleared back to `No response` (D4), the user-facing label is "Morning Prayer" (D5), and no visibility control exists anywhere (D6).

## How the mocks are built

Every root-level `.html` file is a direct entry point. It loads:

1. [`assets/styles.css`](assets/styles.css), the shared responsive visual system.
2. [`assets/core.js`](assets/core.js), the common application/auth/dialog shell and small prototype interactions.
3. One screen module (`pages-auth.js`, `pages-core.js`, `pages-account.js`, or `pages-dialogs.js`).

This keeps each URL independently reviewable while avoiding copied shell markup. Buttons, radio-card choices, reminder switches, RSVP controls, copy actions, and success toasts are illustrative. No data leaves the browser.

The mocks target desktop and 320 px mobile layouts, support keyboard-visible focus, use semantic landmarks and status text, honor reduced-motion preferences, and avoid color-only status meaning. They are design evidence, not a substitute for a formal WCAG 2.2 AA audit of the implemented Angular application.

## Screen inventory

### Identity, onboarding, invite, and workspace

| File | State or page | Primary spec source |
|---|---|---|
| [`auth-welcome.html`](auth-welcome.html) | Personal-email OTP sign-in; no corporate SSO, no social IdP | L2-001 |
| [`auth-sign-in-code.html`](auth-sign-in-code.html) | Personal sign-in code, masking, resend/cooldown | L2-001, L2-033 |
| [`onboarding-work-email.html`](onboarding-work-email.html) | Work-address purpose and temporary handling | L2-004, L2-006 |
| [`onboarding-work-code.html`](onboarding-work-code.html) | Separate workplace OTP and implicit provisioning | L2-004, L2-005 |
| [`onboarding-profile-consent.html`](onboarding-profile-consent.html) | Display name, personal notifications, timezone, express consent | L2-003, L2-027 |
| [`invite-preview.html`](invite-preview.html) | Safe invite preview and workplace-verification gate | L2-009 |
| [`workspace-groups.html`](workspace-groups.html) | Joined groups, invite-only; no discovery surface | L2-007, D6 |

The primary sign-in identity, workplace verification address, and notification address are presented as three distinct concepts in this explicit sequence:

```text
personal email sign-in → work email proof → express consent/profile → workspace access
```

### Groups and stewardship

| File | State or page | Primary spec source |
|---|---|---|
| [`create-group.html`](create-group.html) | Group name, timezone, always-unlisted, optional first gathering | L2-007 |
| [`group-created.html`](group-created.html) | Creator becomes Steward; rotating invite and next step | L2-007, L2-008 |
| [`group-overview.html`](group-overview.html) | Next occurrence, local time, RSVP, cancellations, reminder summary | L2-017, L2-018 |
| [`members.html`](members.html) | Member/Steward roles and safe membership management | L2-010 – L2-013 |
| [`group-settings.html`](group-settings.html) | Name, IANA timezone, rotating invite; no visibility control | L2-007, L2-008, D6 |

There is no workspace administrator. Stewardship is group-scoped; one person can be a Steward in one group and a Member in another. No mock contains employer controls, workplace rosters, employer branding settings, management exports, participation analytics, or corporate SSO.

### Gatherings and occurrences

| File | State or page | Primary spec source |
|---|---|---|
| [`gatherings.html`](gatherings.html) | Materialized occurrence list, rolling horizon, cancellations | L2-015, L2-017 |
| [`create-gathering.html`](create-gathering.html) | Exact recurrence/location form and local-time summary | L2-014 |
| [`occurrence-detail.html`](occurrence-detail.html) | Stable occurrence detail and three-state RSVP | L2-017, L2-018 |

The creation page uses a local wall-clock time plus a named IANA timezone. It never makes UTC or a fixed offset the authored value. The schedule demonstrates that 7:40 AM remains 7:40 AM across Toronto's DST transition.

The RSVP model contains exactly `Attending`, `Not attending`, and `No response`. There is no `Maybe`, and a saved response can be switched but not cleared (decision D4).

### Personal settings, notifications, and privacy

| File | State or page | Primary spec source |
|---|---|---|
| [`profile-settings.html`](profile-settings.html) | Minimal profile, domain-only workplace proof, group-scoped roles | L2-003, L2-006 |
| [`notification-settings.html`](notification-settings.html) | Personal email channel, T−15m default on, T−12h default off | L2-020 |
| [`notification-previews.html`](notification-previews.html) | T−15m and T−12h reminder emails and cancellation delivery | L2-021 |
| [`privacy-settings.html`](privacy-settings.html) | Purpose-limited consent, retention, residency, erasure entry | L2-027, L2-030, L2-031 |

Work email appears only during the verification ceremony. Post-verification views show the workplace domain and verification date, never the plaintext address. Reminder artifacts explicitly route to the personal email channel.

### Dialogs

| File | Decision | Guardrail |
|---|---|---|
| [`dialog-share-invite.html`](dialog-share-invite.html) | Copy/share current rotating link | Personal-channel sharing; no tracking |
| [`dialog-rotate-invite.html`](dialog-rotate-invite.html) | Invalidate previous link | Deliberate destructive confirmation |
| [`dialog-promote-member.html`](dialog-promote-member.html) | Member → Steward | Only two roles; authority change is explicit |
| [`dialog-remove-member.html`](dialog-remove-member.html) | Revoke group membership | Immediate access impact |
| [`dialog-leave-group.html`](dialog-leave-group.html) | Leave while another Steward remains | Clear membership loss |
| [`dialog-last-steward.html`](dialog-last-steward.html) | Last Steward attempts to leave | Blocked until a successor is promoted |
| [`dialog-cancel-occurrence.html`](dialog-cancel-occurrence.html) | Cancel one materialized occurrence with note | Recurring series remains active |
| [`dialog-delete-account.html`](dialog-delete-account.html) | Account erasure | Succession check before destructive action |

### Error and lifecycle boards

| File | Included states |
|---|---|
| [`state-auth-errors.html`](state-auth-errors.html) | Incomplete, invalid, expired, used, resend cooldown, rate limit, duplicate-account recovery |
| [`state-invite-errors.html`](state-invite-errors.html) | Invalid/rotated link, wrong workplace, already joined, verification needed, join conflict |
| [`state-form-errors.html`](state-form-errors.html) | Accessible summary; group, recurrence, location validation; decided DST edge policy (D1/D2) |
| [`state-access-errors.html`](state-access-errors.html) | Verification required, Steward-only, membership removed, generic unavailable/no existence leak |
| [`state-system-errors.html`](state-system-errors.html) | Loading, offline, retry, session expired, stale conflict, service error |
| [`state-content-lifecycle.html`](state-content-lifecycle.html) | Empty group/schedule, cancelled and past occurrence, invite rotation, account erasure |

These boards define reusable copy and hierarchy. Originating happy-path screens also carry contextual states where they materially change the layout.

Cross-workspace, unlisted, removed, and unauthorized resources use a common "unavailable" treatment when a more specific message would confirm sensitive existence. Unexpected errors never echo workplace addresses, tenant identifiers, or server details.

## MVP coverage matrix

| Requirement | Evidence in this folder | Result |
|---|---|---|
| G1: group plus first gathering in under five minutes | Group creation, optional schedule, creation success, invite flow | Covered |
| G2: clear recurring gathering and RSVP signal | Overview, occurrence list/detail, reminders | Covered |
| G3: group survives founder departure | Members, promotion/leave/last-Steward dialogs | Covered |
| G4: participation not legible to employer | Auth language, work/personal channel split, privacy page, absent employer surfaces | Covered |
| §5.1 workplace as boundary—not authority | Workspace groups list, role-specific app shell | Covered |
| §5.2 hash-only work-address retention and personal delivery | Work OTP, profile, notifications, privacy, delivery examples | Covered |
| §6.1 creation, invite, two roles, last-Steward invariant | Group screens and membership dialogs | Covered |
| §6.2 recurrence fields and presets | Gathering creation and validation board | Covered |
| §6.2 materialized, stable occurrences | Schedule, detail, cancellation/lifecycle board | Covered |
| §6.2 DST-safe local wall time | Creation copy, schedule examples, decided policy D1/D2 | Covered |
| §6.2 RSVP without Maybe | Overview, detail, state boards | Covered |
| §6.2 T−12h/T−15m email reminders | Settings and delivery previews | Covered |
| §7.2 OTP without corporate SSO or social IdP | Auth screens and explicit guardrail copy | Covered |
| §7.3 tenant isolation | Invite/access error treatment | Covered at mock level |
| §7.4 authority-only audit events | Membership copy; no reading/activity UI | Covered at mock level |
| §8 express consent and erasure | Onboarding, privacy page, erasure dialog | Covered at mock level |
| §8 WCAG 2.2 AA | Shared semantic/focus/reflow patterns | Designed toward; implementation audit still required |
| §5.3 discovery, §6.3 prayer requests, §6.4 announcements, presence, push | No mocks by design | Deferred (see `../specs/L1.md` scope boundary) |

## Decisions

[`product-decisions.html`](product-decisions.html) is now a decision record rather than an open-question board:

**Decided for MVP** (authoritative text in `../specs/L2.md`):

1. D1 — nonexistent spring-forward times shift forward by the gap length.
2. D2 — ambiguous fall-back times resolve to the earlier instant.
3. D3 — reminders go to all active members except those who RSVP'd `Not attending`, per member toggles.
4. D4 — an RSVP can be switched but never cleared back to `No response`.
5. D5 — the user-facing label is "Morning Prayer"; "Lauds" is internal only.
6. D6 — every group is `Unlisted`; no `Discoverable` level is offered.

**Still open** (post-MVP): annual workplace re-verification (§11.1) and the inactive-sole-steward succession offer (§11.2).

Additional PRD gaps are intentionally not converted into controls: series edit/deactivation semantics, group archive/delete, invite expiration, Steward demotion, removed-member rejoining, full roster visibility for Members, and reminder preference scope.

## Negative-requirement audit

The mocks intentionally contain none of the following:

- employer, HR, compliance, or workspace-administrator persona/surface
- corporate SSO, social IdP, or employer-tenant login
- notification delivery to the verified work address
- plaintext work address in profile/settings after verification
- global or cross-workplace directory of people or groups
- any workplace discovery surface or `Discoverable` visibility level
- push notifications or lock-screen previews
- prayer requests, sensitivity levels, or acknowledgments (deferred feature; no UI)
- announcements (deferred feature; no UI)
- live presence or real-time connection UI (deferred feature)
- additional group roles beyond Member and Steward
- a path for the last active Steward to leave without succession
- RSVP `Maybe`, or clearing a saved RSVP back to `No response`
- raw UTC or fixed-offset recurrence authoring
- an audit trail of who read group content
- spiritual formation, devotion, or growth scoring
- hosted video, payments, giving, or content-library UI

## Review checklist

When the specs change, update the matching mock, this inventory, and the catalog card. Before accepting an implementation based on these screens, verify:

- authorization hides Steward-only controls for Members and still enforces permissions server-side;
- errors do not confirm cross-workspace or restricted-resource existence;
- work OTP messages are the only mail sent to the work address;
- real timezone and DST tests cover `America/Toronto`, including the skipped 02:30 and repeated 01:30 hours per D1/D2;
- dynamic status changes use appropriate live regions without stealing focus;
- keyboard, 200% zoom, 320 px reflow, target size, contrast, and screen-reader testing pass WCAG 2.2 AA.
