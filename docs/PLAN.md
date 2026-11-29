# Milestone plan

Budget: about 4 hours a week. Each milestone is one or two small pull requests.
If a milestone grows past a few hours, cut it down to a simpler version.

| # | Milestone | Who writes the key parts |
| --- | --- | --- |
| M0 | Solution skeleton, docker-compose for SQL Server, CI workflow, branch protection, README stub, ADRs, LEARNING.md | Mentor: boilerplate. **Rob: GitHub Actions workflow, branch protection.** |
| M1 | Domain entities + budget "remaining / over budget" logic, MSTest tests (TDD) | **Rob** |
| M2 | EF Core + migrations, CRUD API, Swagger, ASP.NET Core Identity, integration tests (WebApplicationFactory + Testcontainers) | **Rob** writes endpoints; mentor reviews |
| M3 | CSV import: parse, validate, dedupe | **Rob** |
| M4 | React + TypeScript shell (Vite), typed API client from OpenAPI, CRUD screens, Vitest, ESLint in CI | Mentor scaffolds; **Rob** builds components |
| M5 | Budget views + 2–3 charts, one Playwright E2E test | **Rob** |
| M6 | AI: category suggestion (structured output) and monthly summary (tool use), behind `IAiService`, feature flag, graceful fallback | **Rob**, mentor reviews prompts and security |
| M7 | Coverage report + badge, runbook, ADR cleanup, architecture diagram, LEARNING.md review | Both |
| M8 | *(stretch)* Azure free tier: budget alert first, App Service F1 + Azure SQL free offer, OIDC deploy, documented teardown | **Rob** |

Every milestone ends with three check questions in `docs/milestones/`.

## Decisions made so far

- Repo: `rsreed19/spendingtracker` (public), default branch `master`.
- Front end: React + TypeScript instead of Angular ([ADR 0002](adr/0002-react-typescript-front-end.md)).
- AI: provider-neutral `IAiService` interface, Claude first ([ADR 0005](adr/0005-ai-behind-an-interface.md)).
- Auth: simple ASP.NET Core Identity ([ADR 0004](adr/0004-aspnet-core-identity.md)).
- Dev machine: Windows with Docker Desktop.
- Tests: MSTest instead of xUnit (Rob's choice, 2026-11-28).
