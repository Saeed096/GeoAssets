# TC-72 — Every function with the keyboard only
Criteria: F-12.AC-02 (partial), F-12.AC-06 · Task: T-18 · Kind: Manual (own script)
Languages / devices: AR + EN · computer (1280 × 800) and phone portrait (375 × 812, emulated)

Why partial: that an administrator can do everything from a phone is finished on a real phone, by touch (TC-75).

## Steps and expected result
In a separate Docker project with the synthetic data. Only key presses: Tab, Enter, Space, arrows, + and −, Escape. The script answers the file window of the system. It also puts the location for step 6 into the form.
1. Sign in. Switch the language and back.
2. The skip link leads to the content.
3. Search. Open the filter, choose a category and a status, apply. Open another page of the result.
4. "Show on the map" moves the focus to the map. Arrows move it, + and − zoom, and Tab leaves it.
5. Open the details of an asset from the list.
6. Register an asset with name, category, status, location, photo and notes. With assets nearby the dialog opens, and Tab stays inside it.
7. Edit: remove the photo and keep it again, change the status, save.
8. Delete: Escape closes the dialog and the focus returns to the button. Confirm deletes the asset.
9. Categories: add one, then delete it, with Escape in between.
10. Users: create an account, set a new password, deactivate, reactivate, and use the switch on the edit page.
11. The session warning: "Stay signed in" closes it.
12. Sign out.
13. With a one-time password, the new-password page opens and the new password is saved.
14. No page and no dialog keeps the focus: Tab goes round in a dialog and leaves every page at its end.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · steps 1–12 in four runs (AR and EN, computer and phone size), step 13 once (sign-in in Arabic, the form in English, computer), step 14 on 41 screens and states, by Claude, in Edge driven by a script. Renaming a category: the form and its Tab order only; saving it was checked in TC-33 | Pass | — |

## Observed, not a failure
- Tab skips the calendar buttons in the filter menu (TC-37). The dates can be typed.
- Escape does not close the nearby warning. This is intended (T-13): the user must choose.
