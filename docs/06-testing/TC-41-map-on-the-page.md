# TC-41 — The map's files, texts and legend
Criteria: F-08.AC-09, F-08.AC-13, F-08.AC-01 (partial) · Task: T-11 · Kind: Automated (`AssetMapTests`, trait `TC=TC-41`)
Languages / devices: AR + EN · not device-dependent

Why partial: moving and zooming are in TC-42.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-41"`; Docker must be running).
1. A signed-in user reads the basemap file in parts. A guest gets no part of it.
2. Without the basemap file the page still opens.
3. The compose file gives the app the basemap folder, read-only (D-029).
4. The buttons, the map's name, its title, its help, its messages and the legend are in the page language. The title says whether all assets, a result or no assets are shown.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree · all steps | Pass | — |
