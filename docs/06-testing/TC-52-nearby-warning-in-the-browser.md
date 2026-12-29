# TC-52 — The nearby warning in the browser
Criteria: F-07.AC-01, F-07.AC-05, F-07.AC-06, F-07.AC-08, F-07.AC-09, F-07.AC-10, F-07.AC-12 (partial) · Task: T-13 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets. Assets 1 and 2 are 9.9 m apart.
1. Pick the location of asset 1, then its category. The warning appears under the map with both assets and their distances. It goes away with another category, and comes back with the first one.
2. With the keyboard only, choose a photo and save. The dialog opens over the form, without leaving the page. The focus is on "Go back and change", with a clear ring. Escape does not close it, and Tab reaches the list (when it scrolls) and both buttons.
3. "Go back and change" closes the dialog. The focus is on "Save asset", and the entered values and the photo are still there.
4. Save again and choose "Save anyway". The asset is saved with its photo.
5. When the live check cannot answer, the save still warns. The dialog says that the photo must be chosen again. After it is chosen, the next warning does not say so, and the asset is saved with the photo.
6. With nothing nearby, the asset is saved at once. Pressing the button twice saves one asset. After the browser's Back button, a new save checks again.
7. A language switch in the middle keeps the location and category, and the warning appears in the new language.
8. At 375 × 812 and 640 × 400 the page does not scroll sideways, and the whole list can be read.
9. A viewer gets "access denied" on the page and 403 from the live check.
10. The browser asks no other site for anything. The console has no error, and the container log has no password and no unexpected warning.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-13 working tree, first version · step 2: no focus ring on the button (NDS leaves it out). Step 8: at 640 × 400 only one line of the list could be seen. Step 5: the line about the photo stayed after it was chosen again. All fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | f706369 + T-13 working tree · steps 1–10, by Claude, in Edge driven by a script (key presses and sizes emulated; the script set the starting location and the category, and answered the system's file window). Steps 1–5 and 8 in both languages | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom and a screen reader. Planned in T-18 | — | — |
