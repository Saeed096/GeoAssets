# D-016 — Where the code lives and how it is organized
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001, D-008, D-009; all F-xx; `docs/05-implementation/README.md` ("code lives outside `docs/`, location decided in Design")

## Context
Phase 05 needs a place for the code. The repository today holds the process documents, `design-system/` and the prototypes. One developer builds the POC in 6–8 weeks (D-001 inputs). Every task (T-xx) should be traceable to its code.

## Options considered
### Option A — `src/` and `tests/` in this repository; one web project; folders by feature
- Layout:
  - `src/GeoAssets.Web/` with `Features/Assets`, `Features/Categories`, `Features/Users`, `Features/Dashboard`, `Features/Account` and `Shared/`;
  - `tests/GeoAssets.Tests/`;
  - `deploy/` for the Docker files.
- Pros:
  - Documents, decisions and code travel together, so a commit can name its T-xx and its D-xxx side by side.
  - Each feature's page, service and queries sit together, which matches tasks that deliver one feature at a time.
- Cons:
  - The repository is public (pushed 2026-12-13), so the code is public too. That is the user's choice, but it must stay free of secrets.
### Option B — A separate code repository
- Pros: clean separation.
- Cons:
  - Traceability between T-xx and commits crosses two repositories.
  - A second remote to manage, for one developer.
### Option C — Layered "clean architecture" with several projects (Domain, Application, Infrastructure, Web)
- Pros: strict boundaries, familiar in large .NET teams.
- Cons:
  - Four projects and their mapping code for about 14 features. That is over-engineering for a POC (D-001, C10).

## Decision
Option A. Business rules sit in a service class per feature, never in pages or JavaScript (architecture §2), so the rules can still be tested on their own.

## Rationale
- **Traceability.** Option A keeps one place for process and code, which serves the strict T-xx → F-xx traceability.
- **Right size.** Feature folders give the separation that matters without C's extra projects.
- **Fewer remotes.** B adds a second repository for no gain with one developer.

## Consequences
- **No secrets in git.** Secrets stay out of git through environment variables and an ignored local secrets file (D-013). `.gitignore` is extended in the first task.
- **Commit messages.** Each commit names its T-xx.
- **Revisit if:** the code is handed to another team that wants its own repository, or the repository must become private while the documents stay shared.
