# TC-15 — The map library, fonts and icons come from the app itself
Criteria: F-08.AC-01 (partial) · Task: T-05 · Kind: Automated (`MapFilesTests`, trait `TC=TC-15`)
Languages / devices: not language- or device-dependent

Why partial: F-08.AC-01 is about moving and zooming the map (TC-42).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-15"`; Docker must be running).
1. Each library file is served and is the pinned version (SHA-256).
2. Arabic and Latin font files and the icons are served unchanged.
3. The map code names no other site, except the link in the OpenStreetMap credit.
4. The build makes a compressed copy of every font (D-031).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 7486d3b + T-05 working tree · steps 1–4 | Pass | — |
| 2026-12-29 | 46c7360 + T-11 working tree · steps 1–4, with the scripts of the real map | Pass | — |
