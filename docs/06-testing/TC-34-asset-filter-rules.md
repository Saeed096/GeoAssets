# TC-34 — The shared asset filter follows the search, order and filter rules
Criteria: F-09.AC-02, F-09.AC-04, F-09.AC-06, F-09.AC-07, F-09.AC-08, F-09.AC-10, F-09.AC-11, F-09.AC-21, F-09.AC-22, F-09.AC-12 (partial) · Task: T-10 · Kind: Automated (`AssetFilterTests`, trait `TC=TC-34`)
Languages / devices: Arabic and English names · not device-dependent

Why partial: the map does not exist yet. This proves that one filter object gives one result, whoever uses it (BR-11). T-11 proves that the map points use it (AC-12).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-34"`; Docker must be running). Every search runs in PostgreSQL.
1. BR-23 rules 1–8, one test per rule, with the Q-40 examples in both directions, such as «احمد» ↔ «أحمد». An asset number is found with 0–9 and with ٠–٩.
2. BR-23 rule 9: without search text, the newest asset comes first. (Rule 10 is in TC-35.)
3. BR-24 rule 1: every word must be in the name, in any order. One missing word means no match.
4. BR-24 rule 2: «ال» at the start of a word is ignored only when at least three letters remain.
5. BR-24 rule 3: names that hold the whole phrase come first, then the newest.
6. `%`, `_` and `\` are ordinary characters. Very long or odd text finds nothing and causes no error. Empty text finds everything.
7. The asset with the typed number comes before names that hold the same digits.
8. Deleted assets are hidden, and "Out of service" assets are not (BR-5, BR-6).
9. One or several categories; one or several statuses; a date range with both ends, checked at midnight Saudi time; all of them together. A text that is not a date is reported and not applied.
10. The address of a filter, read again, gives the same filter (BR-11).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 81f0380 + T-10 working tree · all steps, 62 tests; full suite, 387 of 387 pass | Pass | — |
