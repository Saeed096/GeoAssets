# TC-29 — User management in the browser
Criteria: F-02.AC-10, F-02.AC-12, F-02.AC-13, F-02.AC-14, F-02.AC-16 (partial) · Task: T-08 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the synthetic data loaded (51 accounts). Steps 1–6 use the keyboard only.
1. `/users`: Tab goes through the skip link, header, menu, "Create user", then the actions of each row. The focus is always visible.
2. Edit: the switch changes with Space. Saving returns to the list with a message.
3. Deactivate opens a dialog that names the account. Escape closes it, and the focus returns to the button. Confirming shows a message and the new state.
4. Reset password opens a dialog with the focus in the field. A short password turns the rule red and is not sent. When the server refuses it, the dialog opens again with the reason. A valid one shows a message.
5. Create, in English: an existing name in other letters is refused next to the field. The name and role stay, and the password is cleared. A new name creates the account.
6. On your own account the role and the switch are disabled.
7. The three list pages open with the page links.
8. At 640 × 400 and 375 × 812 no page scrolls sideways. The table scrolls inside its own box, and the focused button comes into view. The dialogs fit.
9. No typed password is in the container log.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 9123d10 + T-08 working tree · steps 1–9, Claude desktop app's built-in browser (Chromium), key presses sent by Claude, emulated sizes. Steps 1–4 in Arabic, 5–7 in English, 8 in both | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, contrast and a screen reader. Planned in T-18 | — | — |
