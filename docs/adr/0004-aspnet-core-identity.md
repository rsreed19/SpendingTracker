# 0004. Simple ASP.NET Core Identity for auth

Date: 2026-11-28 · Status: Accepted

## Context
The app holds (fake) personal finance data and will be deployed publicly as a stretch goal,
so it needs authentication. A full external identity provider is more than this project needs.

## Decision
Use **ASP.NET Core Identity** with the built-in Identity API endpoints
(`MapIdentityApi`, introduced in .NET 8), storing users in the same SQL Server database through EF Core.
Each account, category and transaction belongs to a user. No roles, no external logins.

## Consequences
- Small amount of code, well documented, familiar from .NET work.
- The React app must handle login and token/cookie storage; we'll choose cookie auth for the
  SPA to avoid storing tokens in `localStorage`.
- Every query must filter by the current user. Integration tests should check that one user
  can't read another user's data.
