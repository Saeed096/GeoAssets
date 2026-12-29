# TC-28 — Only administrators reach user management
Criteria: F-02.AC-11, F-01.AC-10 (partial), F-01.AC-11 (partial), F-13.AC-02 (partial) · Task: T-08 · Kind: Automated (`UserAccessTests`, trait `TC=TC-28`)
Languages / devices: not language- or device-dependent

Why partial: F-01 and F-13 cover every administrator page. This proves the user pages. Each later task repeats it for its own (T-09, T-12, T-14, T-15).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-28"`; Docker must be running).
1. A viewer who types `/users`, `/users/new` or `/users/{id}/edit` gets the access-denied page.
2. A viewer who posts directly to each of the five addresses that save is refused, and nothing changes.
3. An administrator's post without the antiforgery token is refused with 400, and nothing changes.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 9123d10 + T-08 working tree · all steps; full suite, 270 of 270 pass | Pass | — |
