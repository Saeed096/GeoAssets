# TC-59 — The dashboard counts equal the asset list, also after every kind of change
Criteria: F-10.AC-04, F-10.AC-05, F-10.AC-06 (partial), F-04.AC-14 (partial) · Task: T-16 · Kind: Automated (`DashboardMatchesListTests`, trait `TC=TC-59`)
Languages / devices: AR · not language- or device-dependent

Why partial:
- **F-04.AC-14:** this is its dashboard part, which was still open. The list and the map points are in TC-44. Together they cover the whole criterion.
- **F-10.AC-06:** only the registration goes through its page. The status, the category and the deletion are changed in the database, because the edit page (T-14) and the delete function (T-15) are not in this build.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-59"`; Docker must be running). At the start there are four assets in one category and a second category without assets. After each change the dashboard is opened again. Its total, its three status counts and its two category counts are compared with the expected numbers and with the totals that the list shows: `/assets`, `/assets?status=…` and `/assets?category=…`.
1. An administrator registers an "Out of service" asset in the form at `/assets/new`: the total, that status and that category each grow by one.
2. The status of an asset changes: it moves from one status count to the other. The total stays.
3. The category of an asset changes: it moves from one category count to the other. The total stays.
4. An asset is deleted (`Asset.MarkDeleted`): it leaves the total, its status and its category (BR-5, BR-10).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-16 working tree · all steps | Pass | — |
