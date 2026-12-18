# T-01 — Project skeleton, Docker setup and test tooling
Status: Done (2026-12-18). Notes: [05-implementation/T-01](../05-implementation/T-01-project-skeleton-and-deployment.md). Tests: TC-01, TC-02
Features: F-13, F-14
Decisions: D-001, D-008, D-010, D-016; added during the task: D-021, D-022, D-023
Size: M · Week 1 · Depends on: —

## What
- Create the code layout from D-016:
  - `src/GeoAssets.Web/` with feature folders;
  - `tests/GeoAssets.Tests/`;
  - `deploy/docker-compose.yml` with two containers, `app` and `db` (PostgreSQL 18 + PostGIS).
- Wire configuration and secrets: environment variables and an ignored local file. Extend `.gitignore`.
- Set up HTTPS with HTTP redirect (F-13).
- Set up structured JSON logs that use Saudi time (F-13).
- Run EF Core migrations on start.
- Choose the automated test tools and record the choice as a new D-xxx (unit and integration tests against a real PostGIS).

## Recommended approach and why
- **Approach: a running "empty" system first, then features.** The skeleton must run end to end on day one: `docker compose up` gives an empty HTTPS page backed by a real PostGIS. This is the walking-skeleton approach.
- **Why it suits the business.**
  - The client judges the POC on working requirements. A deployable system from week 1 means every later feature is demonstrable as soon as it is done.
  - Deployment problems surface early, not in the demo week.
- **Integration tests against a real PostGIS, not an in-memory database.** The 10 m and inside-Kingdom rules depend on PostGIS functions. A fake database would pass tests that fail in reality.
- **Rejected alternative.** Building features first and the Docker setup at the end. It saves a day now, but puts deployment risk in the last week.

## Done when
- [x] `docker compose up` on a clean Linux machine starts both containers and serves an HTTPS page; HTTP redirects to HTTPS. (TC-01: clean Linux Docker host and Docker Desktop, 2026-12-18)
- [x] No secret is in git: a search of the repository finds no password or key. (Secrets are generated into a Docker volume, D-023; search of all committable files, 2026-12-18)
- [x] Logs are JSON with Saudi-time stamps, and contain no passwords. (TC-02; D-022)
- [x] One sample integration test runs against PostGIS in CI or locally with one command. (`dotnet test`, Testcontainers; TC-01, TC-02)
- [x] The test-tool decision is recorded as D-xxx. ([D-021](../decisions/D-021-test-tooling.md); also [D-022](../decisions/D-022-structured-logging.md) logs, [D-023](../decisions/D-023-https-certificate-and-generated-secrets.md) certificate and secrets)
