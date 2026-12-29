# TC-45 — The location must be inside the Kingdom
Criteria: F-04.AC-09, F-04.AC-10 · Task: T-12 · Kind: Automated (`RegisterLocationTests`, trait `TC=TC-45`)
Languages / devices: not device-dependent; the message in English is in TC-44

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-45"`; Docker must be running).
1. The live check is skipped. A save with a point in Kuwait, Bahrain or the Red Sea, or with the two numbers swapped, is refused with a clear message, and nothing is saved.
2. Values that are not a place (NaN, infinity, out of range, text, a comma in the number) count as no location. The live check answers 400.
3. Points in Haql, Farasan, the Empty Quarter, Arar and the territorial sea off Jeddah are saved.
4. The live check answers `insideKingdom` and `nearby`, and nothing else (`nearby` since T-13; its content is in TC-50).
5. The live check refuses a request without a point or without the antiforgery token.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree · all steps | Pass | — |
| 2026-12-29 | f706369 + T-13 working tree · all steps, step 4 with `nearby` | Pass | — |
