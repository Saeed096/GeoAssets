# TC-32 — Only administrators reach category management
Criteria: F-03.AC-09, F-01.AC-10 (partial), F-01.AC-11 (partial), F-13.AC-02 (partial) · Task: T-09 · Kind: Automated (`CategoryAccessTests`, trait `TC=TC-32`)
Languages / devices: not language- or device-dependent

Why partial: F-01 and F-13 cover every administrator page. This proves the category pages; TC-28 proves the user pages. T-12, T-14 and T-15 repeat it for theirs.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-32"`; Docker must be running).
1. A viewer who types `/categories`, `/categories/new` or `/categories/{id}/edit` gets the access-denied page. The viewer's menu has no link to it.
2. A viewer who posts directly to add, rename or delete is refused, and nothing changes.
3. An administrator's post without the antiforgery token is refused with 400, and nothing changes.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | e7a54b6 + T-09 working tree · all steps; full suite, 309 of 309 pass | Pass | — |
