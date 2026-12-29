# T-01 implementation notes — project skeleton, Docker and test tooling
Task: [T-01](../04-planning/T-01-project-skeleton-and-deployment.md) · Features: F-13, F-14 · Decisions: D-001, D-008, D-010, D-016, **D-021, D-022, D-023** (new, accepted 2026-12-18)
Date: 2026-12-18 · Tests: [TC-01](../06-testing/TC-01-https-and-database-startup.md), [TC-02](../06-testing/TC-02-json-logs-saudi-time-no-secrets.md)

## What was built
| Item | Where | Serves |
|---|---|---|
| Solution, SDK pin, shared build settings | `GeoAssets.slnx`, `global.json`, `Directory.Build.props` | D-016 |
| Web app: Razor Pages rooted at `Features/` (empty slice folders Assets, Categories, Users, Dashboard, Account) and `Shared/` | `src/GeoAssets.Web/` | D-016, architecture §1a |
| Empty Arabic-first page and a general error page with no internal details | `Features/Index.cshtml`, `Features/Error.cshtml` | walking skeleton; F-13.AC-07 (T-02 replaces both with the NDS shell) |
| HTTPS with HTTP → HTTPS redirect (307), HSTS outside Development | `Program.cs` | F-13.AC-05 |
| JSON log lines in Saudi time (`+03:00`) | `Shared/Logging/SaudiJsonConsoleFormatter.cs`, `Shared/Time/SaudiTime.cs` | F-13.AC-08, D-022, D-008 |
| EF Core + Npgsql + NetTopologySuite; password read from a file; migrations on start with retry | `Shared/Data/` | D-008, D-010, D-023 |
| First migration `InitialPostGis` (enables `postgis`; tables come in T-04) | `Shared/Data/Migrations/` | D-010 |
| `/health` → `Healthy` / `Unhealthy`, no details | `Program.cs` | Docker check, TC-01 |
| Docker: `init` (secrets), `db` (PostGIS 18-3.7), `app` | `deploy/` | D-001, D-023 |
| Tests: xUnit v3 + WebApplicationFactory + Testcontainers, traits `TC=TC-xx` | `tests/GeoAssets.Tests/` | D-021, D-020 |
| Coverage script | `tools/trace-check.cs` | D-020, D-021 |
| `.gitignore`, `.dockerignore`, `.gitattributes` (`*.sh` LF) | repository root | D-016 |

## How to run
| What | Command (repository root) |
|---|---|
| Start the system | `docker compose -f deploy/docker-compose.yml up -d --build` → `https://localhost:8443` (HTTP `8080` redirects) |
| Other ports or host name | set `HTTP_PORT`, `HTTPS_PORT`, `GEOASSETS_HOST` in the environment or in `deploy/.env` (git-ignored) |
| Stop / remove everything including data and secrets | `docker compose -f deploy/docker-compose.yml down` / `down -v` |
| All tests (Docker must be running) | `dotnet test` |
| One test case | `dotnet test -- --filter-trait "TC=TC-01"` |
| Coverage report | `dotnet run tools/trace-check.cs` (add `-- --strict` to fail on broken links) |
| New migration | `dotnet tool restore`, then `dotnet ef migrations add <Name> --project src/GeoAssets.Web --output-dir Shared/Data/Migrations` |

Prerequisites: .NET 10 SDK (10.0.405 installed on the developer machine on 2026-12-18) and Docker.

## Choices made inside the decisions (no new D-xxx needed)
- **Packages stay on the 10.x line.** .NET 11 and EF Core 11 were released before this task; D-008 fixes .NET 10 LTS, so Npgsql EF 10.0.4 and Microsoft 10.0.16 packages are pinned.
- **PostGIS image `postgis/postgis:18-3.7`**, matching D-010 (PostgreSQL 18, PostGIS 3.7 manual). A test keeps the test image equal to the compose image.
- **`dotnet test` uses Microsoft.Testing.Platform** (`global.json` `test.runner`). The .NET 10 SDK no longer runs xUnit v3 through VSTest. Consequence: the trait filter is `dotnet test -- --filter-trait "TC=TC-01"`; the example `--filter TC=TC-01` written in D-021 is the old VSTest form. The choice in D-021 is unchanged.
- **Secret file permissions** in the volume: `db_password` 0440 owned by the app user (1654) with the postgres group (999); `tls.key` 0400 for the app user. The app runs as the image's non-root user.
- **No database port is published**; the database is reachable only on the compose network (architecture §1).
- **Npgsql GSS encryption is disabled** in the connection string. The runtime image has no Kerberos library and the POC uses password sign-in to the database.
- **First-start log is clean.** EF Core 10 reads `__EFMigrationsHistory` before creating it and logs that as an Error. The app creates the history table first (`IHistoryRepository.CreateIfNotExistsAsync`); TC-02 checks that a clean start logs no Error.
- **TC template, one word added:** a criterion a TC proves only in part is written `F-xx.AC-nn (partial)` and does not count as covered (D-021 "Rules that follow").

## Deviations from the plan
None in scope. One environment item: on the developer machine port 8080 is used by another project's container, so the local check ran with `HTTP_PORT=8081`. The default stays 8080.

## Verification (2026-12-18)
- `dotnet test`: 6 of 6 pass (TC-01: 4, TC-02: 2), about 9 s with the PostGIS image cached.
- Docker Desktop (Linux engine), from empty volumes: `init` exits 0, `db` healthy, `app` running; HTTP → 307 → `https://localhost:8443/`; HTTPS 200; `/health` Healthy; a restart applies 0 migrations; every app log line is JSON with `+03:00`; the 40-character database password appears 0 times in the logs and in `docker inspect`.
- Clean Linux host: a throw-away `docker:dind` container (Alpine Linux, empty Docker, no cached images) given only the files git would commit. `docker compose up -d --build` built and started everything in 5 min 20 s with the default ports; HTTP 8080 → 307 → HTTPS 8443; HTTPS 200; `/health` Healthy; 0 non-JSON and 0 Error log lines; the password 0 times in logs and `docker inspect`. The container was removed afterwards.
- Secret search over every file git would commit (184 files, `design-system/` and `.claude/` searched separately for private keys): no password, key or certificate. Local secret files are ignored (`git check-ignore` confirmed).
- `dotnet run tools/trace-check.cs -- --strict`: 196 criteria, 2 TCs, no broken links; progress 1 of 196 (F-13.AC-05). A temporary TC without a result and a BUG without a TC were both reported and made the strict run fail (exit 1).

## Follow-ups for later tasks (not done here)
- **T-07 (done):** Data Protection keys are kept inside the container and are lost on restart (two warnings at start). Before cookie sign-in, store the keys on a volume (or in the database) so sessions survive a restart; architecture §6 already lists this for scale-out.
- **T-07 (done):** security events (sign-in, refused actions) and user-password checks extend TC-02's partial criteria with a new TC.
- **T-21:** the demo browser must trust the self-signed certificate, or the certificate in the `secrets` volume is replaced (D-023).
- **HSTS** is sent only for non-localhost host names (ASP.NET Core default); check it on the demo host name in T-19/T-21.
