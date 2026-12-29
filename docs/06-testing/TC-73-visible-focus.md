# TC-73 — The focus is visible at every stop
Criteria: F-12.AC-07 · Task: T-18 · Kind: Manual (own script and screenshots)
Languages / devices: AR + EN · computer (1280 × 800) and phone portrait (375 × 812, emulated)

## Steps and expected result
1. Tab through every screen and state of TC-71. Each stop is inside the window, is not covered, and has a ring or, in a field, the thick dark line under it.
2. The photo field of the register and edit pages has one stop, with a ring.
3. When Tab leaves the user menu, the focus is not behind the dark layer.
4. Open each dialog with the keyboard: users (password, deactivate, reactivate), categories (form, delete), delete an asset, nearby warning, session warning. The focus is in the dialog and can be seen.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · 4,051 stops on 41 screens and states, plus the forced password change, by Claude, in Edge driven by a script. Stops without a ring were looked at in screenshots. One screen that did not open in time was repeated. Steps 1 and 4 as expected | Fail | BUG-10 (step 2), BUG-14 (step 3) |
| 2026-12-29 | dd7b6f1 (with T-17, T-19 and the fixes) · the same script, 4,060 stops on 41 screens and states. No stop is covered or outside the window. Without a ring are only the fields, which have the thick dark line | Pass | BUG-10, BUG-14 (fixed) |

## The open question about the dialogs (T-13)
**Answered: the other dialogs need no fix.** Opened by keyboard, they show this:

| Dialog | Focus goes to | Visible |
|---|---|---|
| Delete an asset, delete a category, deactivate, reactivate | the close button | a black ring |
| Category form, new password | the first field | the thick dark line under the field |
| Nearby warning | "Go back and change" | a black ring (the T-13 fix) |
| Session warning | the dialog itself, so a screen reader reads it as a whole | no ring, because nothing is ready to be pressed. The first Tab puts a ring on "Stay signed in" |
