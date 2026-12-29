# TC-05 — The development pages do not exist outside Development
Criteria: F-01.AC-01 (partial) · Task: T-02 · Kind: Automated (`DevelopmentAidsTests`, trait `TC=TC-05`)
Languages / devices: not language-dependent

Why: the check pages of T-02 and T-03 are for developers only. The one of T-05 was removed by T-11. T-07 removed the fake user of T-02, and its test with it. Partial: F-01.AC-01 as a whole is TC-20.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-05"`; the test host runs as "Testing", not Development):
1. `TC05_Development_check_pages_are_not_found_outside_development`: the pages return 404, also for a signed-in administrator.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 246c9f3 + T-02 working tree · `dotnet test` on Windows 11 + Docker Desktop 28.5 | Pass | — |
| 2026-12-18 | 246c9f3 + T-02 working tree · Docker image (Production): `/dev/nds-check` 404 (TC-04 step 5) | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
