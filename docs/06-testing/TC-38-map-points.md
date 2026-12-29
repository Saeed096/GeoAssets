# TC-38 — The map holds exactly the assets of the list result
Criteria: F-08.AC-02, F-08.AC-04, F-09.AC-12, F-08.AC-05 (partial), F-01.AC-09 (partial) · Task: T-11 · Kind: Automated (`MapPointsTests`, trait `TC=TC-38`)
Languages / devices: not language- or device-dependent

Why partial: grouping close points happens in the browser (TC-42). Viewers also reach the dashboard (T-16).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-38"`; Docker must be running).
1. For each kind of filter (none, several words, a number, category, status, dates, several together) `/api/assets/points` returns exactly the assets of all pages of the list (BR-11). A deleted asset is never there (BR-5). "Out of service" assets are (BR-6).
2. A search without a match gives an empty map.
3. A point holds the saved location, the number and the status, and nothing else.
4. The answer is compressed, and the browser does not keep it.
5. A guest gets no points.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree · all steps | Pass | — |
