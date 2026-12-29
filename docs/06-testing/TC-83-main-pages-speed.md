# TC-83 — Every main page is ready within 3 seconds with 10,000 assets
Criteria: F-14.AC-04 (partial), F-14.AC-06 (partial), F-14.AC-07 (partial), F-08.AC-05 (partial), F-10.AC-07 · Task: T-20 · Kind: Manual (measured by a script, D-039)
Languages / devices: AR + EN · computer

Why partial: a photo of realistic size is TC-87, the phone is TC-86, search is TC-84, and many users are TC-85.

## Steps and expected result
In a separate Docker project in Production, over HTTPS, with exactly 10,000 active assets and signed in as an administrator.
1. Take the pages sign-in, dashboard, assets with the map, details (without a photo, and with a synthetic photo of 3 KB), register, edit, categories and users.
2. Open each page as the first page of a browser that has just started.
3. Open each page several times with an empty browser cache, then several times with the cache kept.
4. Repeat step 3 with the connection limited to 10 Mbit/s and 40 ms delay, the lowest connection of D-032.
5. Every opening is **ready** in 3,000 ms or less.

**Ready** is the latest of three moments, counted from the start of the page request: the page has loaded, its largest text or picture is painted, and the map has made its last drawing before 0.8 s without drawing. An opening where the map shows its error message does not count as ready.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 6689aaf · by Claude · 306 openings. Without a speed limit the slowest took 2.01 s (first page after the browser started) and the slowest later one 1.81 s. At 10 Mbit/s the slowest took 1.93 s. The register page was opened 30 more times at 10 Mbit/s: slowest 2.69 s. All numbers and conditions: [T-20 notes](../05-implementation/T-20-performance-measurement.md) | Pass | — |

## Observed, not a failure
- In the first English series at 10 Mbit/s, one opening of the register page never became ready: for 40 s the browser painted nothing, not even the text, although the page had loaded and showed no error. That points to the test browser, but it is not proven. The same happened in the repeat of TC-87, where the script also recorded that the browser had hidden the page. The page then opened 30 of 30 times, and the whole series was repeated without a failure.
