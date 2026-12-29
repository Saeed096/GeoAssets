# TC-60 — The dashboard opens within 3 seconds with 10,000 assets
Criteria: F-10.AC-07 (partial), F-14.AC-04 (partial) · Task: T-16 · Kind: Automated (`DashboardSpeedTests`, trait `TC=TC-60`)
Languages / devices: AR · the test machine only

Why partial: this is a first measurement, from the request to the whole page, without a browser or a network. TC-61 adds a browser on the same computer. The final measurement, in both languages and on a computer and a phone, is T-20.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-60"`; Docker must be running). To see the numbers: `tests/GeoAssets.Tests/bin/Debug/net10.0/GeoAssets.Tests.exe -trait "TC=TC-60" -showliveoutput`.
1. The 10,000 synthetic assets are loaded.
2. The dashboard opens 11 times. Every time takes less than 3 seconds.
3. The total, the sum of the statuses and the sum of the categories are 10,000 each time.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-16 working tree · first opening 66 ms, then median 13 ms and slowest 16 ms of 10 | Pass | — |
