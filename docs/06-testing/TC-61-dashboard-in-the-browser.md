# TC-61 — The dashboard in the browser
Criteria: F-10.AC-07 (partial), F-10.AC-10, F-10.AC-11 (partial), F-14.AC-04 (partial), F-14.AC-06 (partial) · Task: T-16 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18 (AC-11). The final speed measurement, also on a phone, is T-20 (AC-07).

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets.
1. After sign-in the dashboard opens. Its texts and numbers are complete, in Arabic for an administrator and in English for a viewer.
2. Keyboard only: from `/assets`, Tab reaches "Dashboard" in the side menu, and Enter opens `/`. The focus is always visible.
3. Keyboard only at 640 × 400: Page Down and End scroll the page to the total row of the table. The page has nothing to operate below the menu.
4. At 375 × 812 and 640 × 400 nothing scrolls sideways, the table included, and no text is cut.
5. Without any category and asset the page shows zeros, "No categories yet." and the total row.
6. The page is ready in less than 3,000 ms, five times without the browser cache and five times with it. **Ready** is the later of the end of loading and the last large text painted.
7. The browser asks no other site for anything. The console has no error from the page, and the container log has no password and no unexpected warning.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-16 working tree · steps 1–7, by Claude, in Edge driven by a script (key presses and sizes emulated). Steps 1, 2, 4 and 6: administrator in Arabic, viewer in English. Step 3: viewer in Arabic. Step 5: viewer in Arabic, administrator in English. Step 6: 67 to 146 ms | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |

## Observed, not a failure
- The browser asks for `/favicon.ico` by itself, and the app has none, so the console shows a 401 before sign-in and a 404 after it. This is on every page and is older than this task.
