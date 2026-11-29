# 0003. SQL Server in a local Docker container

Date: 2026-11-28 · Status: Accepted

## Context
The production-like target (stretch goal) is Azure SQL. Local development should use the
same engine without installing SQL Server on the machine.

## Decision
Run SQL Server 2022 Developer edition from `docker-compose.yml`. The SA password is read
from a git-ignored `.env` file; `.env.example` documents the variable. The port is bound to
`127.0.0.1` so the database isn't exposed to the local network. Integration tests (M2) will
use Testcontainers so they don't depend on this container.

## Consequences
- Same SQL dialect locally and in Azure SQL.
- Needs Docker Desktop (WSL 2 backend) on Windows; the container uses about 2 GB RAM.
- Developer edition is free for development and testing only, never for production.
