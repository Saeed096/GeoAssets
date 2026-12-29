# TC-43 — The assets page with its map is ready within 3 seconds
Criteria: F-14.AC-04 (partial), F-14.AC-06 (partial), F-08.AC-05 (partial) · Task: T-11 · Kind: Manual
Languages / devices: AR + EN · computer

Why partial: only this page, on this computer. T-20 measures every main page, also on a phone (D-032).

## Steps and expected result
1. Load the 10,000 synthetic assets and sign in.
2. Open `/assets` five times with an empty browser cache and five times without emptying it, in each language.
3. The map is ready in 3,000 ms or less every time. **Ready** is the last frame the map draws before 0.8 s without drawing, counted from the start of the page request. It includes the fading in of the names.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree · 20 openings, slowest 1.17 s. Numbers in the [T-11 notes](../05-implementation/T-11-asset-map-and-details.md) | Pass | — |
