# D-021 — Automated test tools, TC-xx marking and the coverage script
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: T-01 (and every later T-xx that adds tests); D-008, D-010, D-020; F-13, F-14; all F-xx.AC-nn through TC-xx

## Context
T-01 asks for the test tools to be chosen and recorded (unit tests, and integration tests against a **real PostGIS**). D-020 adds three needs:
- every automated test shows its `TC-xx` in its name or a trait;
- each TC links to `F-xx.AC-nn`;
- a small script reports criteria without a TC, TCs without a result, and bugs without a TC.

Constraints:
- **Real database.** The 10 m (BR-4) and inside-Kingdom (BR-3) rules are PostGIS functions. A fake database would pass tests that fail in reality (T-01).
- **One command, on Windows and on a clean Linux machine.** The only shared prerequisites are the .NET 10 SDK and Docker. Python and PowerShell 7 are not installed on the developer machine (checked 2026-12-18).
- **Free tools.** FluentAssertions 8 and later need a paid licence for commercial use, so it is not an option.

## Options considered
### Part 1 — Test framework
#### Option A — xUnit v3
- Pros: the default in ASP.NET Core documentation and samples; `[Trait("TC", "TC-01")]` is built in and can be filtered (`dotnet test --filter TC=TC-01`); one class instance per test keeps tests independent; shared fixtures (one database container for all tests) are built in.
- Cons: v3 changed some APIs from v2, so older blog examples need care.
#### Option B — NUnit 4
- Pros: mature; `[Category("TC-01")]` and `[Property]` do the same job; rich constraint asserts.
- Cons: a shared instance per class makes state leak between tests easier; less used in ASP.NET Core samples.
#### Option C — MSTest
- Pros: Microsoft-supported; `[TestCategory]`.
- Cons: fewer community examples for integration testing with containers; no gain here over A.

### Part 2 — The database the integration tests run against
#### Option A — Testcontainers for .NET: each test run starts its own throw-away PostGIS container, same image as `deploy/docker-compose.yml`
- Pros: the real PostGIS version used in production; clean data every run; `dotnet test` is the one command — no manual start; works the same on Windows, Linux and a CI runner with Docker.
- Cons: needs Docker running; about 5–10 s to start the container once per run.
#### Option B — Tests use the `db` container from docker compose
- Pros: no extra library.
- Cons: two commands (start compose, then test); tests can damage the demo data; results depend on what is already in the database.
#### Option C — EF Core in-memory provider or SQLite
- Pros: fast, no Docker.
- Cons: **rejected by T-01**: no PostGIS functions, so the spatial rules cannot be tested.

### Part 3 — Coverage script (D-020)
#### Option A — A single-file C# program run with `dotnet run tools/trace-check.cs` (.NET 10 file-based apps)
- Pros: needs only the .NET 10 SDK, which the project needs anyway; same language as the app; runs on Windows and Linux.
- Cons: the first run compiles it (a few seconds).
#### Option B — Python script
- Pros: short to write.
- Cons: Python is not installed on the developer machine; one more runtime to maintain.
#### Option C — PowerShell script
- Pros: no compile step.
- Cons: Windows PowerShell 5.1 is not on Linux; PowerShell 7 is not installed.

## Decision
- **xUnit v3** with **Microsoft.AspNetCore.Mvc.Testing** (runs the whole app in the test) and **Testcontainers.PostgreSql** using the same PostGIS image as the `db` container. Plain xUnit `Assert`, no assertion library.
- Every test carries `[Trait("TC", "TC-xx")]`, and its name starts with the TC (`TC01_Http_redirects_to_https`).
- The coverage script is `tools/trace-check.cs`, run with `dotnet run tools/trace-check.cs`.

## Rationale
- **xUnit v3** is the best-documented choice for ASP.NET Core integration tests, and its trait gives the D-020 TC link with a filter for free. NUnit and MSTest would work, but give nothing extra here.
- **Testcontainers** is the only option that is both a real PostGIS (T-01) and one command (T-01 "Done when"). Option B makes results depend on leftover data; Option C cannot test the spatial rules.
- **A C# script** keeps the prerequisites to the .NET SDK and Docker, which the project already needs.

## Rules that follow
- **TC files.** Each automated TC file (`docs/06-testing/TC-xx-*.md`) names its test methods. The script checks that each named TC trait in `tests/` has a TC file and the other way round.
- **Partial coverage.** When a TC proves only part of a criterion (for example the log format now, the sign-in events in T-07), its file writes the criterion as `F-13.AC-08 (partial)`. The script counts a criterion as covered only when at least one TC covers it without "(partial)". This keeps the D-020 progress figure honest. It adds one word to the D-020 TC template; it does not change D-020's rules.
- **Results.** The results table in each TC file stays the record (D-020). The script reads it; it does not write it.

## Consequences
- **Prerequisites for developers and CI:** .NET 10 SDK and Docker. Docker must be running for `dotnet test`.
- **Cost:** about 5–10 s per test run to start the PostGIS container.
- **T-18 and T-20** choose their own accessibility and performance tools (separate D-xxx); manual checks are recorded as TC results (D-020).
- **Revisit if:** test runs become slow enough to hurt (then share one container across runs, or split unit and integration runs), or the client mandates a test-management tool (D-020).
