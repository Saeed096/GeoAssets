# TC-05 — T-02's development aids are off outside Development
Criteria: F-01.AC-01 (partial) · Task: T-02 · Kind: Automated (`DevelopmentAidsTests`, trait `TC=TC-05`)
Languages / devices: not language-dependent

Why: before sign-in exists (T-07), T-02 lets a developer see the administrator or viewer shell with a configured fake user, and adds a page with an NDS modal and tabs to check the scripts. Neither may work on the demo or any non-Development system, or someone would appear signed in without signing in. Partial: F-01.AC-01 as a whole is T-07's.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-05"`; the test host runs as "Testing", not Development):
1. `TC05_Configured_shell_role_is_ignored_outside_development`: with `DevelopmentShell:Role = admin` configured, `/` shows the guest shell: no side menu, no user menu, no user name.
2. `TC05_Development_check_pages_are_not_found_outside_development`: `/dev/nds-check` and `/dev/language-check` (T-03) return 404.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 246c9f3 + T-02 working tree · `dotnet test` on Windows 11 + Docker Desktop 28.5 | Pass | — |
| 2026-12-18 | 246c9f3 + T-02 working tree · Docker image (Production): `/dev/nds-check` 404 (TC-04 step 5) | Pass | — |
