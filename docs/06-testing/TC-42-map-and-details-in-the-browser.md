# TC-42 — The asset map and details in the browser
Criteria: F-08.AC-01, F-08.AC-03, F-08.AC-05, F-08.AC-07, F-08.AC-09, F-08.AC-10, F-08.AC-11, F-08.AC-12, F-08.AC-14 (partial), F-09.AC-17 · Task: T-11 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom and a screen reader are checked by a person in T-18 (AC-14).

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets, as a viewer and as an administrator.
1. `/assets` shows the whole Kingdom, with counts that group close assets. The basemap has no grey area outside the Kingdom, near or far.
2. A click on a group zooms in. Each status has its own colour and sign, and the legend explains them. No legend text is cut.
3. A click on a marker opens the details. "Back" and "Show on the map" keep the filter and the page. The shown asset has a ring around it, and a line under the map names it.
4. Keyboard only: Tab goes through the search, the map buttons, the map, the credit and then each asset of the list, and leaves the page. Enter on a name opens its details. Enter on "Show on the map" moves the focus to the map. The focus is always visible.
5. On the map, the arrows move it, + and − zoom, and Shift with an arrow does not turn it.
6. A search with no result shows an empty map that says so. A wrong number shows "not found".
7. One finger, and the mouse wheel, scroll the page past the map. The map's help stays under the fixed header.
8. At 640 × 400 and 375 × 812 no page scrolls sideways.
9. When the points or the basemap do not load, the page says so.
10. The browser asks no other site for anything. No password and no unexpected warning is in the container log.
11. Borders, groups and markers have a contrast of at least 3:1 with the land and the sea (AX-2).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree, first version · step 1: grey area west of Egypt. Step 7: the map's help covered the fixed header. Details page: an English name on the Arabic page was at the far left. All fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | 46c7360 + T-11 working tree · steps 1–11, by Claude, in the Claude desktop app's built-in browser and in Edge driven by a script (key presses, touch and sizes emulated). Steps 1–3 and 6 in Arabic, step 8 in both languages, step 4 for both roles | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom and a screen reader. Planned in T-18 | — | — |

## Observed, not a failure
- Contrast, computed from the colours: borders 4.8–6.7 (1.4–2.0 before), groups 3.1–4.3 and with a white ring, marker outline 11.4 or more.
- In one of six script runs "Show on the map" did not move the focus. Two browsers were running at the same time. It did not happen again in five repeats, and the cause was not found.
- Two assets at the same spot: the click opens the upper one. The list reaches both.
