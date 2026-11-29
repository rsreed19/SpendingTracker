# 0001. Layered solution structure

Date: 2026-11-28 · Status: Accepted

## Context
The app is small, but it should show clear separation of concerns and be easy to unit test.
Full Clean Architecture (Application layer, MediatR, CQRS) adds ceremony a solo, 4-hour-a-week
project doesn't need.

## Decision
Three source projects, with dependencies pointing inwards:
- **Domain**: entities and business rules (for example, "remaining budget"). No framework references.
- **Infrastructure**: EF Core, SQL Server, and external services such as the AI provider.
- **Api**: ASP.NET Core host, controllers, DI wiring.

Two test projects: **UnitTests** (Domain) and **IntegrationTests** (Api via WebApplicationFactory).
Shared build settings (nullable, warnings as errors, analyzers) live in `Directory.Build.props`.

## Consequences
- Domain logic is testable without a database or web host.
- No separate Application layer. If controllers get fat, we can add one later in a new ADR.
- Warnings as errors means CI fails on analyzer warnings, so code quality issues surface early.
