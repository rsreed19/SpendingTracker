# Learning log

An honest record of who built what, so I only claim on my resume what I actually did.

- **Me**: I wrote it (with review feedback).
- **Mentor**: written by my AI mentor/pair programmer, usually boilerplate. I reviewed it.
- **AI-generated**: produced at runtime by an AI feature of the app (from M6).

## M0: Skeleton + CI

| Item | Built by | Notes |
| --- | --- | --- |
| Solution and project layout, `Directory.Build.props`, `.editorconfig` | Mentor | `dotnet new` templates, then trimmed |
| `/health` endpoint and the integration smoke test | Mentor | |
| Switch test projects from xUnit to MSTest | Mentor | At my request |
| `docker-compose.yml` for SQL Server, `.env.example` | Mentor | |
| README stub, PLAN.md, ADRs 0001–0005 | Mentor | Decisions were mine; wording was the mentor's |
| GitHub Actions CI workflow (`.github/workflows/ci.yml`) | **Me** | *to do* |
| Branch protection on `master` | **Me** | *to do* |

### What I learned
- *(fill in after M0: e.g. what `actions/setup-dotnet` does, why `--no-restore`/`--no-build`, how required status checks work)*
