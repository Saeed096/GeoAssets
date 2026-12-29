# TC-36 — Search and filters answer within 2 seconds with 10,000 assets
Criteria: F-09.AC-15 (partial), F-14.AC-05 (partial) · Task: T-10 · Kind: Automated (`AssetListSpeedTests`, trait `TC=TC-36`)
Languages / devices: AR · the test machine only

Why partial: this is the first measurement, from the request to the whole page, on the development computer and without a browser or a network. The final one, in both languages and on a computer and a phone, is T-20.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-36"`; Docker must be running). To see the numbers: `tests/GeoAssets.Tests/bin/Debug/net10.0/GeoAssets.Tests.exe -trait "TC=TC-36" -showliveoutput`.
1. The 10,000 synthetic assets are loaded.
2. The first request after the start takes less than 2 seconds.
3. Each of the nine searches below runs 10 times. The slowest run takes less than 2 seconds.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 81f0380 + T-10 working tree · numbers below | Pass | — |

| Search | Median | Slowest of 10 |
|---|---|---|
| First request after the start | 303 ms | — |
| No filter | 17 ms | 22 ms |
| Last page (400) | 16 ms | 36 ms |
| Asset number | 19 ms | 52 ms |
| One word | 20 ms | 46 ms |
| One letter | 21 ms | 28 ms |
| Several words | 14 ms | 40 ms |
| Words without a match | 12 ms | 34 ms |
| Status and dates | 13 ms | 77 ms |
| Search and all filters | 15 ms | 43 ms |
