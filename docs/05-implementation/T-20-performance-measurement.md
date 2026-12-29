# T-20 implementation notes — Performance measurement
Task: [T-20](../04-planning/T-20-performance-measurement.md) · Features: F-14 (and F-08, F-09, F-10) · Decisions: D-010, D-011, D-032, [D-039](../decisions/D-039-performance-measurement-tool.md)
Date: 2026-12-29 · Tests: TC-83 to TC-87 · State: the computer is done, the phone is open

## Result so far
| Target | Slowest value on the computer | Result |
|---|---|---|
| Main pages, 3 s | 2.01 s without a speed limit, 2.69 s at 10 Mbit/s | Met |
| Details page with a photo of 3.4 MB, 3 s | 1.78 s without a speed limit, **5.04 s at 10 Mbit/s** | **Missed** before the fix, [BUG-25](../06-testing/BUG-25-details-page-sends-the-full-photo.md). After it: see below |
| Search and filters, 2 s, list and map | 0.96 s without a speed limit, 1.37 s at 10 Mbit/s | Met |
| C-1, C-2: the same targets with several users | pages 1.86 s, filters 0.98 s | Met |
| C-3: two saves at the same moment | one saved and one refused, 10 of 10 times | Met |
| The same on a phone | — | Not run yet (TC-86) |

## Conditions
| | |
|---|---|
| Computer | Intel i7-13650HX, 24 GB, Intel UHD Graphics, Windows 11 Pro, on mains power. The usual programs of the user were open |
| Browser | Edge 159 without a window, 1440 × 900, driven by a script |
| System | Commit 6689aaf in a Docker project of its own, Production, HTTPS, PostgreSQL 18 with PostGIS. 12 GB and 20 processors for Docker |
| Data | Exactly 10,000 active assets and 50 accounts for the pages and searches |
| Connection | App and browser on the same computer. Two series: without a speed limit, and limited by the browser to 10 Mbit/s with 40 ms delay, the lowest connection of D-032 |
| Certificate | Self-signed. The test browser was told to accept this one key only, so it keeps files as with a trusted certificate |

- **The image was not built from the worktree**, because the computer had no internet. A copy of the image of the `geoassets` project was used. The checksums of all 130 C# and page files inside it are equal to this commit.
- **The photo** was made from a picture of Windows, enlarged to 4000 × 3000 with camera-like noise: 3.4 MB.
- What "ready" means: TC-83. The scripts are not in git (D-039).

## Pages
Seconds until ready, median / slowest. After the browser start: one opening. Without a limit: 5 openings per cell. At 10 Mbit/s: 3 openings per cell.

**Without a speed limit**

| Page | Browser start AR | EN | Empty cache AR | EN | Cache kept AR | EN |
|---|---|---|---|---|---|---|
| Sign-in | 1.10 / 1.10 | 1.00 / 1.00 | 0.15 / 0.17 | 0.12 / 0.16 | 0.13 / 0.14 | 0.12 / 0.12 |
| Dashboard | 1.06 / 1.06 | 1.13 / 1.13 | 0.22 / 0.27 | 0.19 / 0.26 | 0.15 / 0.18 | 0.14 / 0.18 |
| Assets (list + map) | 1.78 / 1.78 | 1.74 / 1.74 | 1.21 / 1.64 | 1.20 / 1.81 | 0.94 / 0.99 | 0.95 / 1.02 |
| Details, no photo | 1.92 / 1.92 | 1.82 / 1.82 | 0.86 / 1.47 | 0.92 / 1.55 | 0.80 / 0.85 | 0.75 / 0.91 |
| Details, photo 3 KB | 1.91 / 1.91 | 1.85 / 1.85 | 0.78 / 0.81 | 0.81 / 0.85 | 0.69 / 0.74 | 0.69 / 0.76 |
| Details, photo 3.4 MB | 1.78 / 1.78 | 1.66 / 1.66 | 0.79 / 0.93 | 0.77 / 0.84 | 0.60 / 0.65 | 0.58 / 0.65 |
| Register | 1.76 / 1.76 | 1.81 / 1.81 | 0.82 / 0.94 | 0.88 / 0.89 | 0.40 / 0.42 | 0.80 / 0.81 |
| Edit | 1.88 / 1.88 | 2.01 / 2.01 | 0.50 / 0.52 | 1.07 / 1.18 | 0.44 / 0.51 | 0.86 / 0.98 |
| Categories | 1.02 / 1.02 | 1.04 / 1.04 | 0.11 / 0.12 | 0.22 / 0.23 | 0.07 / 0.11 | 0.14 / 0.17 |
| Users | 1.17 / 1.17 | 1.09 / 1.09 | 0.17 / 0.18 | 0.15 / 0.20 | 0.13 / 0.14 | 0.11 / 0.12 |

**At 10 Mbit/s**

| Page | Empty cache AR | EN | Cache kept AR | EN |
|---|---|---|---|---|
| Sign-in | 0.53 / 0.55 | 0.48 / 0.48 | 0.18 / 0.19 | 0.17 / 0.20 |
| Dashboard | 0.64 / 0.67 | 0.57 / 0.60 | 0.20 / 0.25 | 0.24 / 0.25 |
| Assets (list + map) | 1.68 / 1.93 | 1.65 / 1.78 | 0.96 / 1.05 | 0.98 / 1.02 |
| Details, no photo | 1.53 / 1.67 | 1.48 / 1.63 | 1.07 / 1.20 | 0.79 / 0.82 |
| Details, photo 3 KB | 1.84 / 1.89 | 1.51 / 1.51 | 1.04 / 1.12 | 0.79 / 0.81 |
| Details, photo 3.4 MB | **4.53 / 5.04** | **3.84 / 3.90** | 0.97 / 1.03 | 0.70 / 0.72 |
| Register | 1.86 / 1.87 | 1.48 / 1.53 | 1.20 / 1.23 | 0.86 / 0.93 |
| Edit | 1.83 / 1.93 | 1.48 / 1.57 | 1.25 / 1.28 | 0.76 / 0.83 |
| Categories | 0.74 / 0.80 | 0.57 / 0.61 | 0.27 / 0.33 | 0.25 / 0.26 |
| Users | 0.81 / 0.88 | 0.63 / 0.63 | 0.34 / 0.41 | 0.28 / 0.30 |

## Search and filters
Seconds from pressing the button, median / slowest. The list comes first, the map follows.

**Without a speed limit** (5 times each)

| Search | List AR | List and map AR | List EN | List and map EN | Assets found AR · EN |
|---|---|---|---|---|---|
| Number | 0.14 / 0.17 | 0.38 / 0.48 | 0.25 / 0.27 | 0.74 / 0.78 | 1 · 1 |
| One word | 0.19 / 0.20 | 0.44 / 0.47 | 0.20 / 0.36 | 0.45 / 0.90 | 420 · 429 |
| Several words | 0.16 / 0.18 | 0.40 / 0.42 | 0.18 / 0.19 | 0.43 / 0.46 | 129 · 162 |
| No match | 0.14 / 0.17 | 0.39 / 0.42 | 0.14 / 0.15 | 0.39 / 0.42 | 0 · 0 |
| Filter: category | 0.16 / 0.19 | 0.42 / 0.44 | 0.19 / 0.19 | 0.43 / 0.46 | 1,286 · 1,279 |
| Filter: status | 0.17 / 0.18 | 0.43 / 0.45 | 0.28 / 0.31 | 0.77 / 0.85 | 1,471 · 1,471 |
| Filter: dates | 0.33 / 0.37 | 0.90 / 0.94 | 0.33 / 0.35 | 0.85 / 0.93 | 2,606 · 2,606 |
| Text + all filters | 0.38 / 0.42 | 0.88 / 0.96 | 0.16 / 0.33 | 0.41 / 0.85 | 74 · 43 |

**At 10 Mbit/s** (3 times each)

| Search | List AR | List and map AR | List EN | List and map EN | Assets found AR · EN |
|---|---|---|---|---|---|
| Number | 0.49 / 0.59 | 1.31 / 1.34 | 0.41 / 0.42 | 0.95 / 0.99 | 1 · 1 |
| One word | 0.59 / 0.63 | 1.30 / 1.31 | 0.45 / 0.47 | 1.00 / 1.01 | 420 · 429 |
| Several words | 0.63 / 0.65 | 1.36 / 1.37 | 0.44 / 0.46 | 0.97 / 0.99 | 129 · 162 |
| No match | 0.58 / 0.60 | 1.29 / 1.32 | 0.46 / 0.48 | 1.02 / 1.03 | 0 · 0 |
| Filter: category | 0.56 / 0.61 | 1.23 / 1.30 | 0.45 / 0.48 | 0.98 / 1.01 | 1,286 · 1,279 |
| Filter: status | 0.57 / 0.59 | 1.32 / 1.32 | 0.43 / 0.48 | 1.00 / 1.03 | 1,471 · 1,471 |
| Filter: dates | 0.58 / 0.61 | 1.36 / 1.36 | 0.45 / 0.48 | 1.00 / 1.03 | 2,606 · 2,606 |
| Text + all filters | 0.56 / 0.59 | 1.28 / 1.28 | 0.46 / 0.47 | 1.01 / 1.03 | 74 · 43 |

The words differ by language, so the numbers of assets differ too.

## Several users at once
Seconds, median / slowest. "Script" users send the requests of the page, the map points and parts of the basemap, but draw nothing.

| Scenario | What | Value |
|---|---|---|
| C-1 | Map and list ready, 2 real browsers, empty cache | 1.07 / 1.18 |
| C-1 | Filtered list and map ready, 2 real browsers | 0.84 / 0.98 |
| C-1 | Map and list, 8 script users | 0.06 / 0.20 |
| C-1 | Filter, 8 script users | 0.02 / 0.06 |
| C-1 | Saving a new asset with a photo of 3.4 MB (28 saves) | 0.50 / 0.65 |
| C-2 | Dashboard ready, 2 real browsers | 0.23 / 0.31 |
| C-2 | Map and list ready, 2 real browsers | 1.07 / 1.86 |
| C-2 | Sign-in, 23 script users | 0.18 / 0.24 |
| 25 users within one second (extra) | Sign-in, 23 script users | 1.60 / 2.93 |
| C-3 | Two saves at the same moment | 0.01 / 0.03 |

## Where the time goes
- **Not in the server.** One user alone, five times each: every page and search was answered in at most 14 ms, and the 10,000 map points in at most 42 ms. The slowest query took 8 ms (the map points); the slowest search query 5 ms.
- **In the browser.** Starting and drawing the map takes most of the time on `/assets`, the details, and the register and edit forms. Pages without a map are ready in 0.1 to 0.3 s.
- **In the size of the photo** (BUG-25).

## After the fix of BUG-25
Repeated on 1112814 with the laptop **on battery power** (TC-87). Median / slowest, 5 openings per cell, second series:

| Details, photo of 3.4 MB at the upload | Empty cache AR | EN | Cache kept AR | EN |
|---|---|---|---|---|
| 10 Mbit/s | 1.68 / 1.99 | 2.21 / **3.19** | 0.79 / 0.84 | 1.52 / 1.70 |
| Without a speed limit | 0.53 / 0.55 | 0.60 / 0.74 | 1.01 / 1.18 | 0.53 / 0.55 |

- The photo went from 3.3 MB to 300 KB, and the page is as fast as with a photo of 3 KB.
- Single slow openings remain on battery power, with the small photo too. A run on mains power must show whether they go away.
- **For the demo (T-21):** use mains power and switch off sleep.

## Lines that earlier tasks left open for T-20
| From | Question | Answer |
|---|---|---|
| T-10, F-09.AC-15 | Search and filters in 2 s | TC-84: met on the computer |
| T-16, F-10.AC-07 | Dashboard in 3 s | TC-83: met on the computer, 1.13 s at most |
| T-11, F-08.AC-05 | The map with 10,000 assets | TC-83: met on the computer, 1.93 s at most |
| T-06 | Page times with photos of real size | TC-87: missed, BUG-25. The fix works, the final run is open |
| T-05 | English, HTTPS and a real network on the phone | TC-86: not run yet |

## Limits
- Browser, app and database shared one computer. The numbers are good for the POC and are not a capacity figure.
- The browser limited the speed to 10 Mbit/s. That is not a real network.
- One opening of the register page in the test browser never painted anything. It did not happen again (TC-83).

## Open
- **TC-86, the phone:** by the user, in both languages, pages and search. The phone measures itself through a small proxy in front of the test copy, outside the product.
- **BUG-25:** fixed (D-040). TC-87 must run once more on mains power before it is closed.
