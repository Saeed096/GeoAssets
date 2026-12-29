# TC-56 — Only administrators delete assets
Criteria: F-06.AC-08, F-01.AC-10 (partial), F-01.AC-11 (partial), F-13.AC-02 (partial) · Task: T-15 · Kind: Automated (`DeleteAccessTests`, trait `TC=TC-56`)
Languages / devices: not language- or device-dependent

Why partial: the other functions of an administrator are checked with their own tasks.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-56"`; Docker must be running).
1. A viewer sees no delete button and no dialog in the list or the details. A direct post is refused, and the asset stays.
2. A guest is sent to sign-in, and the asset stays.
3. An administrator's post without the antiforgery token is refused with 400, and the asset stays.
4. Opening the delete address, as a link would, deletes nothing.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-15 working tree · all steps; full suite, 511 of 511 pass | Pass | — |
