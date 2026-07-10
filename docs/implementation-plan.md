# Narthex MVP Implementation Plan — .NET 8 + Angular 21

## Context

Implement the slim MVP specified in `docs/specs/L1.md` / `docs/specs/L2.md` (41 L2 requirements, PRD milestones M0 Threshold + M1 Lauds): personal-email OTP identity, workspace verification with implicit tenancy, unlisted groups with rotating invite links, two-role stewardship with the last-steward invariant, DST-correct recurring gatherings with materialized occurrences, three-state RSVP, occurrence cancellation, and personal-email reminders — under layered tenant isolation, privacy, security, WCAG 2.2 AA, and performance requirements. The 34 HTML mocks in `docs/html-mocks/` are the visual reference.

Current state: `backend/` is empty, `e2e/` is empty, `frontend/` is a bare Angular 21 workspace (`angular.json` has `projects: {}`).

Team shape: 4 developers × 4 weeks. Workflow: ATDD — every acceptance test written before implementation, carrying a `// Traces to: L2-xxx` header.

## Decisions made with the user

1. **Identity = backend-issued email OTP + JWT** (not Entra External ID). The backend generates/validates OTP codes, enforcing L2-033 exactly (10-min expiry, single-use, 5-attempt lockout, 60 s resend cooldown, per-address+IP rate limits), and issues its own JWTs. Requires a one-line spec amendment to L2-001 (drop the Entra parenthetical).
2. **Thin Azure track in week 4**: weeks 1–3 run on docker-compose (PostgreSQL 16 + Mailpit); week 4 adds Bicep for Container Apps + PostgreSQL Flexible Server + Key Vault in Canada Central and a GitHub Actions deploy pipeline (satisfies L2-031).

## Hard constraints (user-mandated)

- **Backend**: .NET 8 (pin SDK 8.0.4xx in `global.json`), Clean Architecture (Domain / Application / Infrastructure / Api), MediatR pinned to **12.x** (last Apache-2.0 line; v13+ is commercial), **MVC Controllers** (not minimal APIs), **one file per type**.
- **Frontend**: Angular 21 workspace — application + `api`/`components`/`domain` libraries (Forge shape), standalone components + signals, **BEM CSS naming**, **no single-file components** (separate `.ts`/`.html`/`.scss`), **one file per type** (one model/service/guard per file).
- **E2E**: `e2e/` at repo root — Playwright with Page Object Model.

## Step 0 — scrub real-world references (COMPLETED)

All references to a real employer and to personal identifying information were removed from the repo and replaced with the fictional employer **Northwind Aerospace** (domain `northwind.example`, an RFC 6761-reserved TLD that can never belong to a real organization; meeting-URL slug `northwind-morning`; workspace glyph `NA`). The PRD author line was deleted. Persona first names (Priya, Marcus, Daniel), `example.com` addresses, and masked `p•••••@proton.me` are fictional and were kept. Verified: a repo-wide case-insensitive grep for the removed terms (excluding `node_modules`) returns zero content hits, and `node --check` passes on all edited mock assets.

## Spec amendment (also before implementation)

`docs/specs/L2.md` L2-001: replace "(Microsoft Entra External ID email-OTP flow)" with "(backend-issued OTP; the API generates, emails, and validates single-use codes and issues its own JWT bearer tokens)". No other requirement changes — L2-033's criteria were already written for full OTP control.

## Backend architecture (`backend/`)

```
backend/
  Narthex.sln
  global.json                          # pin .NET 8 SDK
  Directory.Build.props                # net8.0, nullable, implicit usings, warnings-as-errors
  Directory.Packages.props             # central package version pinning (locks MediatR 12.x)
  src/
    Narthex.Domain/                    # entities + enums, one file per type, no dependencies
      Workspace.cs, User.cs, WorkspaceMembership.cs, Group.cs, GroupMembership.cs,
      Gathering.cs, GatheringOccurrence.cs, Rsvp.cs, InviteLink.cs, OtpChallenge.cs,
      AuditEvent.cs, UserConsent.cs, ReminderDispatch.cs, NotificationPreference.cs
      GroupRole.cs, MembershipStatus.cs, OccurrenceStatus.cs, RsvpResponse.cs,
      LocationType.cs, AuditEventType.cs, ReminderKind.cs, OtpPurpose.cs
    Narthex.Application/               # MediatR 12.x CQRS + FluentValidation
      Abstractions/  IAppDbContext, ITenantContext, ICurrentUser, IClock, IEmailSender,
                     IJwtTokenIssuer, IOtpService, IInviteTokenGenerator, IOccurrenceTimeResolver,
                     IRruleExpander
      Behaviors/     ValidationBehavior.cs
      Auth/, WorkspaceVerification/, Groups/, Invitations/, Memberships/,
      Gatherings/, Occurrences/, Rsvps/, Reminders/, Account/, Audit/
        # per feature: XCommand.cs + XCommandHandler.cs + XCommandValidator.cs + XDto.cs (one file per type)
    Narthex.Infrastructure/
      Persistence/   AppDbContext.cs, configurations (one IEntityTypeConfiguration per entity),
                     TenantSaveChangesInterceptor.cs (stamps WorkspaceId on write, L2-023),
                     WorkspaceSessionInterceptor.cs (DbConnectionInterceptor: set_config('app.workspace_id', wid, false)
                     on ConnectionOpened; Npgsql pool reset clears it — NOT SET LOCAL, which is a no-op
                     outside explicit transactions and EF reads run without one; L2-024),
                     Migrations/  (creates roles narthex_app (runtime, no BYPASSRLS) and narthex_system
                     (BYPASSRLS, jobs + anonymous invite preview only); ENABLE + FORCE RLS on every
                     tenant table; policies use current_setting('app.workspace_id', true)::uuid and
                     quote "WorkspaceId"; AuditEvent user FKs are ON DELETE SET NULL per L2-030 AC4)
      Identity/      JwtTokenIssuer.cs, OtpService.cs (hashing, expiry, lockout)
      Email/         SmtpEmailSender.cs (Mailpit dev / ACS or SMTP prod)
      Time/          NodaOccurrenceTimeResolver.cs   # NodaTime Lenient resolver == D1/D2 exactly
      Recurrence/    RruleExpander.cs                # Ical.Net-backed, presets + validated custom
      Jobs/          OccurrenceMaterializationJob.cs, ReminderDispatchJob.cs (Quartz)
    Narthex.Api/
      Program.cs
      Controllers/   AuthController, WorkspaceVerificationController, GroupsController,
                     InvitationsController, MembershipsController, GatheringsController,
                     OccurrencesController, RsvpsController, NotificationSettingsController,
                     AccountController, HealthController        # matches PRD §7.5 routes
      Contracts/     one request/response record per file
      Middleware/    ExceptionHandlingMiddleware.cs (generic "unavailable" + correlation id, L2-035),
                     SecurityHeadersMiddleware.cs (L2-036), TenantContextMiddleware.cs (L2-022)
  tests/
    Narthex.AcceptanceTests/           # WebApplicationFactory + Testcontainers.PostgreSql
      # one folder per L1 area; every file starts with  // Traces to: L2-xxx
      TenantIsolation/CrossTenantLeakageTests.cs     # L2-025: seeded two-workspace sweep as narthex_app, CI-gating
      TenantIsolation/PooledConnectionBleedTests.cs  # L2-024: two tenants concurrently, Maximum Pool Size=2
      Model/TenantModelConventionTests.cs            # L2-023: reflection over EF model
      Model/RlsPolicyCoverageTests.cs                # L2-024: asserts relrowsecurity AND relforcerowsecurity AND policy per tenant table
      Security/RouteSurfaceTests.cs                  # L2-026: route-table sweep — no roster/export/aggregate/admin endpoints
    Narthex.UnitTests/                 # DST (L2-016), RRULE expansion, invariants, OTP rules
```

Key packages (central-pinned): `MediatR 12.5.0`, `FluentValidation 11.x` + `FluentValidation.DependencyInjectionExtensions 11.x` (NOT the deprecated FluentValidation.AspNetCore), `Microsoft.EntityFrameworkCore 8.0.x`, `Npgsql.EntityFrameworkCore.PostgreSQL 8.0.x`, `Quartz.Extensions.Hosting 3.x`, `NodaTime 3.2.x`, `Ical.Net 4.x` (pinned; constrained per DST note below), `Microsoft.AspNetCore.Authentication.JwtBearer 8.0.x`, `AspNetCore.HealthChecks.NpgSql`, `Serilog.AspNetCore`, `Testcontainers.PostgreSql`, `xunit`, `Respawn` (must run over the owner/admin connection — RLS would filter its deletes under narthex_app). FluentAssertions, if used at all, pinned to 7.x (v8+ is commercially licensed — same trap as MediatR 13).

Key mechanisms:
- **Tenancy (L2-022..026)**: JWT gains a `workspace_id` claim after verification. `TenantContextMiddleware` populates `ITenantContext` from the validated token only. EF model convention applies a global query filter to every entity implementing `ITenantScoped`; a reflection test fails if a tenant entity lacks the filter. `WorkspaceSessionInterceptor` (a `DbConnectionInterceptor`) runs `set_config('app.workspace_id', wid, false)` on connection open — **not** `SET LOCAL`, which no-ops outside explicit transactions while EF reads run without one; Npgsql's pool reset clears the GUC on return, and a dedicated bleed test runs two tenants over `Maximum Pool Size=2`. Three DB roles: owner (migrations only), `narthex_app` (runtime; tables ENABLE + FORCE RLS so ownership can't bypass), `narthex_system` (BYPASSRLS; used only by Quartz jobs and the anonymous invite-preview read, which legitimately run cross-tenant and would otherwise silently see zero rows). RLS coverage test asserts `relrowsecurity` AND `relforcerowsecurity` AND a policy per tenant table.
- **OTP (L2-001/004/033)**: `OtpChallenge` row per request — salted hash of code, purpose (sign-in vs work verification), expiry, attempt counter, consumed flag. ASP.NET rate limiter partitions by address + IP. Uniform responses regardless of account existence.
- **DST (L2-016, D1/D2)**: store `StartTimeLocal` + IANA zone + RRULE; materialization resolves each local instant per occurrence with NodaTime's `LenientResolver` (skipped → shift forward by gap; ambiguous → earlier). Ical.Net is constrained to expanding zone-less local date-times only — its output is treated as local dates resolved through NodaTime, and it must never produce UTC instants (its own timezone engine would be a second opinion at exactly the DST edges that matter). Golden tests cover the four presets across the March/November `America/Toronto` boundaries including 02:30 and 01:30.
- **Materialization (L2-015)**: Quartz job (hourly) + inline first materialization on gathering create; unique index `(GatheringId, OccursOnUtc)`; idempotent upsert; 90-day rolling window.
- **Reminders (L2-020/021, D3)**: per-minute Quartz job selects occurrences entering T−15m/T−12h windows; audience = active members − declined RSVPs, filtered by preference toggles; `ReminderDispatch` unique `(OccurrenceId, UserId, Kind)` ledger makes re-runs idempotent; cancelled occurrences skipped. Ordering is **claim-then-send**: the ledger row is committed *before* the SMTP send (an email send can't join a DB transaction; committing after the send would duplicate on crash). L2-021 AC3 is at-most-once — a rare dropped email on crash is accepted, with a status column enabling in-window reconciliation.
- **Erasure (L2-030)**: blocked while last active steward of a group with other active members; hard delete of profile/memberships/RSVPs/hashes in one transaction; sole-member groups deleted with the account.
- **Audit (L2-029)**: rows only for join / remove / promote / invite-rotate; no content-read events exist.

## Frontend architecture (`frontend/`)

- Generate into the existing workspace: application `narthex` + libraries `api`, `components`, `domain`; path aliases `@narthex/api|components|domain`. Set workspace schematics: `inlineTemplate: false, inlineStyle: false, style: scss` (enforces no-SFC).
- **Styling**: port the design tokens and visual system from `docs/html-mocks/assets/styles.css` into `styles/` (tokens, base, utilities) restructured as BEM blocks; every component stylesheet uses `.block__element--modifier`.
- **Auth**: signal-based `auth-state.service.ts` (token + profile-complete + workspace-verified state), functional `auth.interceptor.ts` (Bearer header, 401 → re-auth preserving form state per L2-002), guards `auth.guard.ts`, `onboarding.guard.ts`, `workspace-verified.guard.ts` — one file per type in the `api` lib.
- **API contract**: `docs/api-contract.md` is the frozen route/DTO/claims/error-envelope contract between the workstreams — both sides code against it; changes require agreement from both and a version note there.
- **Routes** (from the 34 mocks): `/sign-in`, `/sign-in/code`, `/onboarding/work-email`, `/onboarding/work-code`, `/onboarding/profile`, `/invite/:token`, `/groups`, `/groups/new`, `/groups/:id`, `/groups/:id/gatherings`, `/groups/:id/gatherings/new`, `/groups/:id/members`, `/groups/:id/settings`, `/occurrences/:id`, `/settings/profile`, `/settings/notifications`, `/settings/privacy`, plus error/empty-state routes. The 8 dialog mocks become CDK Dialog (or native `<dialog>`) components in the `components` lib (pure UI — Forge shape puts api-dependent composites in `domain`).
- **A11y/responsive (L2-037/038)**: semantic landmarks, focus management, live regions per the mocks; breakpoints XS<576 / SM / MD / LG / XL; axe checks in CI; bundle budgets in `angular.json` (L2-040).

## E2E (`e2e/`)

Playwright + TypeScript, Page Object Model: `e2e/pages/base.page.ts` (byTestId helper) + one POM per screen; `e2e/tests/*.spec.ts` each headed by `// Traces to: L2-xxx`. Tests run against the docker-compose stack; OTP codes are fetched from Mailpit's REST API (also proves L2-028's "only OTP mail to work address" by inspecting the outbound mailbox).

## Local dev & CI

- `docker-compose.yml` at repo root: `postgres:16`, `mailpit` (SMTP + HTTP API). Backend `dotnet run` (https), frontend `ng serve` with proxy config.
- GitHub Actions: backend build + unit + acceptance (Testcontainers; **leakage suite is a required check** per L2-025), frontend lint/build/test + axe, Playwright job, `dotnet list package --vulnerable` + `npm audit` gates (L2-036), bundle-budget check (L2-040), and a **trace-coverage script** that greps test files for `Traces to: L2-` and reports untested L2 IDs.

## Azure (week 4, L2-031)

Bicep in `infra/`: resource group in `canadacentral` — Container Apps environment + ACR, PostgreSQL Flexible Server, Key Vault (JWT signing key, connection string, mail credentials) accessed via managed identity, Log Analytics. GitHub Actions OIDC deploy. Prod email via Azure Communication Services (or SMTP provider) — dev remains Mailpit.

## Week-by-week (4 developers)

**Week 1 — Foundations** (everything weeks 2–3 depend on):
- Dev A: solution skeleton, Domain entities, `AppDbContext` + configurations + initial migration, tenancy plumbing (query-filter convention, both interceptors, RLS migration), leakage/convention test harness.
- Dev B: OTP + JWT vertical (`AuthController`, `OtpService`, rate limiting, email sender), acceptance tests for L2-001/002/033 first.
- Dev C: Angular app + libs generation, BEM global styles from mocks, app shell (sidebar/topbar), sign-in/onboarding screens, guards/interceptor; Playwright bootstrap in `e2e/`.
- Dev D: docker-compose, CI pipeline, `WebApplicationFactory` + Testcontainers fixture, trace-coverage script, health endpoint + structured logging with PII redaction (L2-031/041).
- **Exit criteria**: OTP sign-in works end-to-end locally; leakage harness runs in CI; `ng serve` shows the shell.

ATDD discipline for weeks 2–3: the developer pairing each vertical writes the red-first acceptance and Playwright specs **before** implementing that vertical — E2E authoring is not deferred to week 4 (week 4 only completes and stabilizes the suite). The L2-039 AC3 no-N+1 check is enforced by an EF command-count interceptor in the acceptance fixture, not by week-3 measurements.

**Week 2 — Core verticals (parallel, minimal overlap)**:
- Dev A: workspace verification + implicit provisioning + hash-only retention + consent (L2-004..006, L2-027).
- Dev B: groups, invite links, preview/join, role enforcement (L2-007..010).
- Dev C: frontend group flows (create/created/overview/members/settings) + invite screens.
- Dev D: gatherings authoring, RRULE expansion, DST resolver + unit tests, materialization job (L2-014..016).

**Week 3 — Completing verticals**:
- Dev A: promote/remove/leave/last-steward (transactional, L2-011..013), audit log (L2-029), account erasure (L2-030).
- Dev B: occurrence list/detail, RSVP, cancellation (L2-017..019); reminder preferences + dispatch job (L2-020/021).
- Dev C: frontend gatherings/occurrence/RSVP/cancellation screens, notification settings, the 8 dialogs.
- Dev D: security sweep — endpoint authz matrix test (L2-032), input-validation pass (L2-034), non-leaky errors (L2-035), headers/CORS (L2-036); perf measurements (L2-039); job observability + alerts (L2-041).

**Week 4 — Hardening, deploy, pilot readiness**:
- A11y audit + fixes (L2-037), responsive sweep at 320/576/768/992/1200 (L2-038), Playwright suite completion, LCP/bundle budgets (L2-040).
- Bicep + deploy pipeline + Key Vault + prod email; staging smoke E2E (L2-031).
- Trace-coverage report closes gaps; buffer for spillover; pilot walkthrough of the five-minute steward path (G1).

## Top risks & mitigations

1. **RLS × connection pooling** — the GUC is set via `set_config(..., false)` on connection open and cleared by Npgsql pool reset; `SET LOCAL` was rejected (no-op outside explicit transactions → FORCE RLS would blank every EF read). Dedicated bleed test runs two tenants concurrently over `Maximum Pool Size=2`.
1b. **Cross-tenant paths silently reading zero rows** — Quartz jobs and the anonymous invite preview run without a tenant GUC; without the `narthex_system` BYPASSRLS role the failure mode is "reminders never send" in staging. An acceptance test runs the materializer under the system role and asserts it sees both seeded tenants.
1c. **Front/back contract drift across parallel streams** — mitigated by the frozen `docs/api-contract.md` plus a weekly green-journey checkpoint (sign-in → group → RSVP) run against the integrated stack.
2. **DST correctness** — NodaTime Lenient resolver matches D1/D2 by construction; CI tests pin the Toronto boundary dates (L2-016 c5).
3. **Duplicate reminders after job restarts** — unique dispatch ledger written in the same transaction as the send-record; Mailpit-count assertions in acceptance tests.
4. **Scope pressure** — a11y and security are continuous (weeks 1–3), not week-4 discoveries; perf targets are measured early, tuned timeboxed.
5. **MediatR licensing drift** — `Directory.Packages.props` pins 12.5.0; CI fails on transitive upgrade to 13+.

## Verification

1. `dotnet test` — unit (DST, RRULE, invariants) + acceptance (auth, tenancy leakage, features) green; trace-coverage script reports every L2 covered or consciously waived.
2. `docker compose up` + `dotnet run` + `ng serve` → manual walk of the steward path: sign in → verify workplace → create group + first gathering (≤ 2 screens) → copy invite → second browser joins → RSVP → cancel one occurrence → reminder email visible in Mailpit at T−15m (clock-shifted test).
3. `npx playwright test` against the compose stack — all POM suites green, including the invite-error and access-error negative paths.
4. Axe CI job: zero WCAG 2.2 A/AA violations; viewport sweep screenshots at the five breakpoints.
5. Week 4: deployed staging URL in Canada Central passes the same Playwright smoke suite over TLS.
