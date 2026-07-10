# Narthex

Narthex is a privacy-sensitive platform for small Christian groups that meet in workplaces. It helps stewards organize recurring gatherings, invite members, manage attendance, and keep the group independent of employer systems and visibility.

The project is under active development. The current repository contains the .NET API and background jobs, the Angular application and shared libraries, PostgreSQL schema and row-level-security setup, Playwright end-to-end tests, and the product and implementation specifications.

## Architecture

| Area | Technology |
| --- | --- |
| API and jobs | ASP.NET Core 8, MediatR, Quartz.NET |
| Data | PostgreSQL 16, EF Core 8, row-level security |
| Web application | Angular 21, TypeScript, SCSS |
| Local email | Mailpit |
| Tests | xUnit, Testcontainers, Vitest, Playwright |

The backend follows a Clean Architecture layout:

- `Narthex.Domain` contains entities, enums, and invariants.
- `Narthex.Application` contains CQRS use cases and abstractions.
- `Narthex.Infrastructure` contains persistence, tenancy, identity, email, recurrence, and job implementations.
- `Narthex.Api` exposes the HTTP API and health endpoint.

Tenant isolation is enforced in both EF Core and PostgreSQL. The runtime database role is subject to PostgreSQL row-level security, while narrowly scoped system work such as background jobs uses a separate role.

## Repository layout

```text
backend/   .NET solution, API, migrations, unit tests, and acceptance tests
db/        PostgreSQL development-role initialization
docs/      Product requirements, specifications, API contract, and HTML mocks
e2e/       Playwright tests and page objects
frontend/  Angular application plus API, component, and domain libraries
```

## Prerequisites

- [.NET SDK 8.0.422](https://dotnet.microsoft.com/download/dotnet/8.0) or a compatible 8.0 patch SDK
- [Node.js 22](https://nodejs.org/) and npm
- [Docker](https://docs.docker.com/get-docker/) with Docker Compose

For local HTTPS, trust the ASP.NET Core development certificate once:

```powershell
dotnet dev-certs https --trust
```

## Run locally

Start PostgreSQL and Mailpit from the repository root:

```powershell
docker compose up -d
```

Prepare and run the API in a second terminal:

```powershell
cd backend
dotnet tool restore
dotnet restore
dotnet ef database update --project src/Narthex.Infrastructure --startup-project src/Narthex.Api
dotnet run --project src/Narthex.Api --urls https://localhost:5001
```

Prepare and run the web application in a third terminal:

```powershell
cd frontend
npm ci
npm start
```

Open the application at <http://localhost:4200>. The Angular development server proxies `/api` and `/health` to the API. Mailpit is available at <http://localhost:8025> for inspecting local OTP and reminder messages.

The credentials and signing key committed in the development configuration are local-only defaults. Production secrets must come from a secret store.

## Validate

Run the backend build and test suites:

```powershell
cd backend
dotnet test Narthex.sln
```

Build the Angular libraries and application:

```powershell
cd frontend
npm ci
npm run build:all
```

The Angular projects do not yet contain unit spec files. Once specs are added, run them with `npm test -- --watch=false`.

Run the Playwright suite while the API dependencies are available:

```powershell
cd e2e
npm ci
npx playwright install chromium
npm run typecheck
npm test
```

## Documentation

- [Product requirements](docs/narthex-prd.md)
- [Implementation plan](docs/implementation-plan.md)
- [API contract](docs/api-contract.md)
- [Level 1 specification](docs/specs/L1.md)
- [Level 2 specification](docs/specs/L2.md)
- [HTML interaction mocks](docs/html-mocks/README.md)
