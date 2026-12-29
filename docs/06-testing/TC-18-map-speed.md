# TC-18 — The map with 10,000 assets is ready within 3 seconds
Criteria: F-14.AC-04 (partial), F-14.AC-06 (partial), F-14.AC-07 (partial) · Task: T-05 · Kind: Manual
Languages / devices: AR + EN · computer + real mid-range phone

**Closed on 2026-12-29:** T-11 removed the test page `/dev/map-check`. The real map is checked by TC-43, and by T-20 for a phone. The results below stay as the record of T-05.

Why partial: this measures the test page only. T-20 measures every main page.

## Steps and expected result
1. Load the synthetic data and open `/dev/map-check`.
2. Press «بدء القياس» and wait for «انتهى القياس». The page reloads five times, then zooms and moves the map.
3. `mapReady` is 3,000 ms or less in every run. Record the device, browser, connection, points size and frame rate in the [T-05 notes](../05-implementation/T-05-map-risk-spike.md).

A phone simulated on a computer does not count as the phone.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 7486d3b + T-05 working tree · **computer**, Edge 159, Arabic and English: slowest opening 2.4 s, usual 0.4–0.5 s, 135 KB of points, 138–144 frames per second. Measured by a script with the page's own timer | Pass | — |
| 2026-12-28 | 7486d3b + T-05 working tree · **phone**, Xiaomi Mi 10T Pro, Chrome 159, Wi-Fi, Arabic, measured by the user: 6.4 s at the first opening, then 2.0, 2.7, 4.6, 2.5 and 2.1 s. 60 frames per second. Two of six openings are over 3 s | Fail | — (the options are in [D-031](../decisions/D-031-map-first-opening-on-a-phone.md)) |
| 2026-12-28 | 7486d3b + T-05 working tree after D-031 · **phone**, same device, Wi-Fi, HTTP, Arabic, measured by the user: 6.2 s at the first opening. The other openings were not received. Weak Wi-Fi | Fail | — |
| 2026-12-28 | 7486d3b + T-05 working tree after D-031 · **phone**, same device, good Wi-Fi (5 GHz), HTTP, Arabic, measured by the user: 1.18 s at the first opening, then 0.76–1.01 s. 60 frames per second. English on the phone is left to T-20 | Pass | — |
