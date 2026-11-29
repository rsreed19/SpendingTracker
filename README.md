# Spending Tracker

<!-- CI badge goes here once the workflow exists (M0 exercise). -->

A small personal budget manager: accounts, categories, transactions, monthly budgets per
category, and a spending dashboard, with optional AI help for categorising transactions and
summarising a month. It's a portfolio and learning project. **It uses fake data only.**

> Status: **M0, skeleton.** The API only exposes `/health` and Swagger so far.
> See [docs/PLAN.md](docs/PLAN.md) for the milestone plan.

## Tech stack

| Area | Choice |
| --- | --- |
| API | ASP.NET Core 11 Web API, Swagger/OpenAPI |
| Data | EF Core 11, SQL Server 2022 (local Docker container) |
| Auth | ASP.NET Core Identity (single user, simple) |
| Front end | React + TypeScript (Vite), Vitest *(from M4)* |
| Tests | MSTest, WebApplicationFactory, Playwright *(one E2E, M5)* |
| CI | GitHub Actions |
| AI | `IAiService` interface, Claude as the first implementation *(M6, optional)* |

Why these? See the [architecture decision records](docs/adr/).

## Getting started (Windows)

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0),
[Docker Desktop](https://www.docker.com/products/docker-desktop/), Git. Node 20+ is needed from M4.

```powershell
git clone https://github.com/rsreed19/spendingtracker.git
cd spendingtracker

# 1. Database (not used by the API until M2, but you can check it starts)
copy .env.example .env      # then edit .env and set your own password
docker compose up -d

# 2. Build and test
dotnet build
dotnet test

# 3. Run the API, then open http://localhost:5151/swagger
dotnet run --project src/SpendingTracker.Api --launch-profile http
```

## Solution layout

```
src/
  SpendingTracker.Api/             ASP.NET Core Web API (controllers, DI wiring, Swagger)
  SpendingTracker.Domain/          Entities and budget rules. No framework dependencies.
  SpendingTracker.Infrastructure/  EF Core, SQL Server, external services (AI provider)
tests/
  SpendingTracker.UnitTests/         MSTest tests for Domain
  SpendingTracker.IntegrationTests/  WebApplicationFactory tests for the API
docs/
  adr/          Architecture decision records
  milestones/   Per-milestone notes and exercises
```

Dependencies point inwards: `Api -> Infrastructure -> Domain`, and `Api -> Domain`.
Domain references nothing.

```mermaid
flowchart LR
    UI["React app (M4)"] -->|HTTP / JSON| API[SpendingTracker.Api]
    API --> INFRA[SpendingTracker.Infrastructure]
    API --> DOMAIN[SpendingTracker.Domain]
    INFRA --> DOMAIN
    INFRA --> DB[(SQL Server)]
    INFRA -.->|optional| LLM[LLM provider]
```

## Documentation

- [Milestone plan](docs/PLAN.md)
- [Architecture decision records](docs/adr/)
- [LEARNING.md](LEARNING.md): who built what (me, mentor, AI)
- Runbook: *coming in M7*

## Contributing workflow

Every change goes through a pull request into `master`. CI must pass before merging.
