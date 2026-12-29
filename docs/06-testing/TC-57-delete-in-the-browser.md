# TC-57 — Deleting an asset in the browser
Criteria: F-06.AC-09, F-06.AC-10, F-06.AC-01, F-06.AC-12 (partial) · Task: T-15 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets, in Arabic and in English. Steps 1–4 use the keyboard only.
1. On page 2 of a filtered list, Tab reaches the delete button of a row, with a visible focus. Enter opens the dialog, and the focus moves into it. Tab never reaches the page behind it.
2. Escape and Cancel close it. The focus returns to the same button, and the asset is still there.
3. Delete returns to the same filter and page, with the message at the top, inside the window.
4. The same from the details page. The address of the deleted asset then says that it was not found.
5. When another request deleted the asset first, the message says so. Pressing the button twice shows only the success message.
6. At 640 × 400 and 375 × 812 the list, the details and the dialog do not scroll sideways, and both buttons of the dialog stay visible, also with a name of 100 letters without a space.
7. A viewer sees no delete button.
8. The browser asks no other site for anything. The console shows only the expected 404 of step 4. The container log has no password and no unexpected warning.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-15 working tree, first version · step 5: a double press showed "deleted" and "not found" together. Step 6: the name of 100 letters made the dialog scroll sideways. Both fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | f706369 + T-15 working tree · steps 1–8 in both languages, by Claude, in Edge driven by a script (key presses and sizes emulated) | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |
