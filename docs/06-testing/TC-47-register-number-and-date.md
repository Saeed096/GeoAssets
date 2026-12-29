# TC-47 — The system gives the number and the date
Criteria: F-04.AC-12, F-04.AC-13 · Task: T-12 · Kind: Automated (`RegisterNumberTests`, trait `TC=TC-47`)
Languages / devices: not language- or device-dependent

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-47"`; Docker must be running).
1. Ten assets saved at the same time get ten different numbers.
2. The number of a deleted asset is not given again.
3. A number, a date or a test-data mark sent with the form is ignored. The page shows today's date in Saudi time as DD/MM/YYYY.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree · all steps | Pass | — |
