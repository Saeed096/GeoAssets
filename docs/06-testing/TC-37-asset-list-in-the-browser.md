# TC-37 — The asset list, search and filters in the browser
Criteria: F-09.AC-03, F-09.AC-13, F-09.AC-14, F-09.AC-16, F-09.AC-17 (partial), F-09.AC-18, F-09.AC-20 (partial) · Task: T-10 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: opening an asset comes with its details page in T-11 (AC-17). A real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18 (AC-20).

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets, signed in as a viewer. Steps 1–6 use the keyboard only.
1. `/assets` shows 10,000 matching assets and 25 rows. Tab goes through the search field, Search, Filter, every checkbox, both dates, Reset and Apply. The focus is always visible.
2. A category, a status and a start date, then Apply: the count, the list and the applied filters agree.
3. Escape closes an open calendar first, then the menu, and the focus returns to Filter.
4. The page links and the menu of hidden pages open other pages and keep the filter.
5. Removing one applied filter keeps the others. "Clear all" returns to 10,000 assets.
6. The language switch keeps the search and the filters. In English only the asset names stay Arabic.
7. A wrong date (31/02/2026), a reversed range and a search with no result each show a clear message.
8. At 640 × 400 and 375 × 812 the page does not scroll sideways; only the table does, inside its own box. The filter menu fits and scrolls, with Reset and Apply visible.
9. No password and no error is in the container log.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 81f0380 + T-10 working tree, first version · step 7: the end date of a range was cut in its chip. Step 8: the name column was very narrow on a phone. Both fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | 81f0380 + T-10 working tree · steps 1–9, Claude desktop app's built-in browser (Chromium), key presses sent by Claude, emulated sizes. Steps 1–5 and 7 in Arabic, 6 in English. Step 8: both sizes in both languages | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |

## Observed, not a failure
- Tab skips the calendar buttons inside the filter menu. This is how the NDS menu moves the focus. The dates can be typed, so nothing is out of reach of the keyboard.
- When the open page is one of the hidden pages, its number shows on the menu button, whose name for a screen reader is only "more pages". The text above the table ("Showing … of …") still tells the position. To be judged in T-18.
