# TC-48 — Only administrators register assets
Criteria: F-04.AC-16, F-01.AC-10 (partial), F-01.AC-11 (partial), F-13.AC-02 (partial) · Task: T-12 · Kind: Automated (`RegisterAccessTests`, trait `TC=TC-48`)
Languages / devices: not language- or device-dependent

Why partial: the other functions of an administrator are checked with their own tasks.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-48"`; Docker must be running).
1. A viewer is refused on the page, the save and the live check, and nothing is saved.
2. A guest is sent to sign-in from the page and the save. The live check answers 401.
3. A save without the antiforgery token is refused.
4. The side menu and the button of the asset list lead administrators to `/assets/new`. Viewers see neither.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree · all steps | Pass | — |
