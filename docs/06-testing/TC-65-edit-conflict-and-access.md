# TC-65 — Two administrators at once, a deleted asset, and administrators only
Criteria: F-05.AC-10, F-05.AC-09 (partial) · Task: T-14 · Kind: Automated (`EditConflictTests`, trait `TC=TC-65`)
Languages / devices: AR

Why partial: the test shows that a second save does not overwrite the current values (design answer 4). That only the current values are kept is in TC-62.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-65"`; Docker must be running).
1. Two administrators open the same asset. The first save works. The second is refused with a clear message, overwrites nothing, keeps what was typed, and links to the current data. Saving again is refused again. After opening the page again, it works.
2. The same when both saves arrive at the same moment, so that only the database can see it.
3. A request without a version, or with a wrong one, is refused.
4. The language switch keeps the version of the form, so it cannot hide a change of a colleague.
5. An asset that was deleted before or during the save, or a number that does not exist, leads to the list with the message of T-15. The deleted row does not change.
6. A viewer gets "access denied" and a guest the sign-in page, on opening and on saving. A viewer sees no Edit. A save without the antiforgery token is refused. Nothing changes.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 0ae2934 + T-14 working tree · all steps | Pass | — |
