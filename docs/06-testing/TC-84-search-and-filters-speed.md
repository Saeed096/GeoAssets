# TC-84 — Search and each filter answer within 2 seconds with 10,000 assets
Criteria: F-14.AC-05, F-14.AC-06 (partial), F-14.AC-07 (partial), F-09.AC-15 · Task: T-20 · Kind: Manual (measured by a script, D-039)
Languages / devices: AR + EN · computer

Why partial: the phone is TC-86, the pages are in TC-83, and many users are in TC-85.

## Steps and expected result
Same system and data as TC-83, signed in as a viewer.
1. On `/assets`, type the text or tick the filter, then press "Search" or "Apply". Eight cases: a number (in Arabic with Arabic-Indic digits), one word, several words, words without a match, a category, a status, a date range, and several words with all filters.
2. Repeat each case with the connection limited to 10 Mbit/s and 40 ms delay (D-032).
3. The time runs from the press of the button. Two moments are recorded: the **list** shows the result, and the **list and the map** both show it (BR-11).
4. Both are 2,000 ms or less every time.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 6689aaf · by Claude · 128 searches. List and map together: slowest 0.96 s without a speed limit and 1.37 s at 10 Mbit/s. The list alone: slowest 0.65 s. All numbers: [T-20 notes](../05-implementation/T-20-performance-measurement.md) | Pass | — |
