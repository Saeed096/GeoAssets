# TC-55 — A deleted asset is hidden everywhere, and its number and category stay taken
Criteria: F-06.AC-04, F-06.AC-05, F-06.AC-06, F-06.AC-02 (partial), F-06.AC-07 (partial) · Task: T-15 · Kind: Automated (`DeletedAssetTests`, trait `TC=TC-55`)
Languages / devices: not language- or device-dependent

Why partial: the dashboard does not exist yet. The test of T-16 must include a deleted asset (AC-02) and an "Out of service" asset (AC-07). The nearby warning (F-06.AC-03) is not tested here: the test of T-13 must include a deleted asset.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-55"`; Docker must be running).
1. Before the delete, an administrator and a viewer find the asset in the list, by name, by number, and with the category and status filters. The map points hold it, and its photo opens.
2. After the delete it is in none of these. Its details and its photo address answer 404 without its name, for the administrator too.
3. Its photo file is still in the photo folder (D-012).
4. The next asset gets a higher number, and the database refuses the old number for another asset.
5. Its category cannot be deleted.
6. An "Out of service" asset stays in the list, on the map and in its details.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-15 working tree · all steps; full suite, 511 of 511 pass | Pass | — |
