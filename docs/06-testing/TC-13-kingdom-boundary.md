# TC-13 — The Kingdom boundary answers inside and outside correctly
Criteria: F-04.AC-09 (partial), F-04.AC-10 (partial) · Task: T-04 · Kind: Automated (`KingdomBoundaryTests`, trait `TC=TC-13`), plus one manual comparison
Languages / devices: not device-dependent

Why partial: this proves the boundary data and the database check. Blocking the save, and its message, are tested with the form in T-12.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-13"`; Docker must be running).
1. 15 points inside are accepted: cities in all regions of the map, Farasan island, Shaybah in the Empty Quarter, and a point at sea about 10 km off Jeddah (proof that the territorial sea is included).
2. 11 points outside are refused: one in each neighbouring country and in Egypt, the middle of the Red Sea, and the middle of the Gulf.
3. One row holds the source, snapshot date and licence.
4. The area is between 1.9 and 2.3 million km² (a rough check that no part is missing).

Manual:

5. Draw the loaded line over the GEOSA official map and compare by eye. Expected: the same land borders; any difference is recorded in the [T-04 notes](../05-implementation/T-04-database-schema-and-boundary.md#comparison-with-the-geosa-official-map) and reported to the user.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 4a9fb05 + T-04 working tree · full suite, 119 of 119 pass; this TC: 28 | Pass | — |
| 2026-12-28 | Step 5 · GEOSA map 1:2,000,000, Edition 1, 2026 (English). No visible difference on the land borders, within the 5 km accuracy of the comparison. At sea our line is closer to the coast (see the notes). | Pass, difference at sea reported | — |
