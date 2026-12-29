# TC-33 — Category management in the browser
Criteria: F-03.AC-10, F-03.AC-11, F-03.AC-12, F-03.AC-13 (partial) · Task: T-09 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the synthetic data loaded (8 categories, all in use). Steps 1–6 use the keyboard only.
1. `/categories`: Tab goes through the skip link, header, menu, "Add category", then the two buttons of each row, whose names say which category. The focus is always visible.
2. "Add category" opens a dialog with the focus in the Arabic name. Saving it empty turns both fields red with a message under each.
3. An English name that exists in other letters is refused under its field. Both names stay, and the focus is in the refused field. A free name saves, and the list shows a message.
4. Escape closes the add dialog and leads to the list. The delete buttons there work.
5. Delete opens a dialog that names the category. Tab stays inside it. Escape returns the focus to the button. A category in use is not deleted, and the message can be closed.
6. In English: the list is sorted by the English names. A rename and the delete of an unused category work, each with a message.
7. With no category, the table says so.
8. At 640 × 400 and 375 × 812 no page scrolls sideways. In the form dialog the fields scroll, and Save and Cancel stay visible, also with two error messages.
9. No typed password and no error is in the container log.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | e7a54b6 + T-09 working tree, first version · step 4 failed: after Escape the page kept the address of the form, and the delete buttons did nothing. Fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | e7a54b6 + T-09 working tree · steps 1–9, Claude desktop app's built-in browser (Chromium), key presses sent by Claude, emulated sizes. Steps 1–5 in Arabic, 6 in English, 7 in Arabic. Step 8: at 640 × 400 both languages; at 375 × 812 the list in both and the form in English | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |
