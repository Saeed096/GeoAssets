# TC-66 — Editing an asset in the browser
Criteria: F-05.AC-01, F-05.AC-05, F-05.AC-07, F-05.AC-10, F-05.AC-11, F-05.AC-12, F-05.AC-15 (partial), F-07.AC-02 · Task: T-14 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets, in Arabic and in English. Steps 2–7 use the keyboard only, except the change of a colleague, which is another request.
1. A marker on the map opens the details of its asset, and Edit is there.
2. Tab reaches the edit button of a row, with a visible focus. The page shows the saved values and the current photo. Typing in the number changes nothing.
3. Change the name, the status and the location. Remove the photo: a line says so, and the focus is on "Keep the photo". Keep it, then choose a new photo: its row replaces "Current photo".
4. Save. The details show the message, the new values and the new photo, although the browser showed the old one before. The filter of the list is still in the address.
5. Edit again, remove the photo and save. The details have no photo, and its address answers 404.
6. With another asset nearby: opening the page, a new name, and "Move location to map centre" on the same place give no warning. A new location warns under the map and in the dialog, without the asset itself. "Go back and change" returns the focus to the save button; "Save anyway" saves.
7. When a colleague saves first, the save is refused with the message, and the typed name stays. The link opens the current data. After a language switch the save is still refused. When a colleague deletes the asset, the save leads to the list with the message.
8. At 640 × 400 and 375 × 812, with a name of 100 letters without a space, nothing scrolls sideways: the form, the removed photo, the dialog, the conflict, the details and the list. Tapping works on the phone size. An empty name is explained at its field.
9. Registering at `/assets/new` with a photo still works on both sizes.
10. A viewer sees no Edit on the list and the details, and gets "access denied" at the address.
11. The browser asks no other site for anything. The console and the container log have no unexpected error, and the log has no password. The number of photo files is the number of assets with a photo.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 0ae2934 + T-14 working tree, first versions · step 3: the row of a new photo was not visible, although it was saved. Step 6: "Move location to map centre" on the same place warned when a coordinate ended in zero. Both fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | 0ae2934 + T-14 working tree · steps 1–11 in both languages, by Claude, in Edge driven by a script (key presses, touch and sizes emulated; the file window of the system was answered by the script). The file count of step 11 was taken before the last fix, which is in the browser script only | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |

## Observed, not a failure
- The console shows the expected 404 of the removed photo and 403 of the viewer, and the older `/favicon.ico` message of every page.
- In some places the map writes the warning "Image "townhall" could not be loaded" (T-11). The map works.
