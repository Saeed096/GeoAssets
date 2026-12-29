# TC-68 — Switching the language in the middle of the work
Criteria: F-11.AC-02 · Task: T-17 · Kind: Manual, plus automated tests for the bugs found (`BilingualScreensTests`, trait `TC=TC-68`)
Languages / devices: AR → EN and EN → AR · computer (1280 × 800)

## Steps and expected result
Each step uses a mouse click on the real switch in the header, starting once in Arabic and once in English, and switching there and back. The address, the scroll position and the typed values are compared before and after.
1. Sign-in page, blank and after a wrong password. The username stays. The password is emptied on purpose (D-014).
2. Register form: name, category, status, location, notes and photo. All stay except the photo, which a browser cannot keep; a message asks to choose it again. The same after the server refused the form.
3. Edit form with changed fields and a removed photo.
4. Category form, add and rename.
5. User form, new and edit: the username and the role stay, the password is emptied.
6. Filtered list on page 2: address, filters, page and scroll position. Then also a search text and a filter that were not sent yet. Then the list with one asset shown on the map.
7. Dashboard, category list, users page 2, details, change password, access denied and session ended.

## Result per screen (2026-12-29, build cf2df09)
This is the first check. After the fixes, every "Fail" below is "Pass" (see Results).

| Screen | AR → EN | EN → AR |
|---|---|---|
| Sign in; sign in refused | Pass | Pass |
| Register asset; refused by the server | Pass | Pass |
| Edit asset | Pass | Pass |
| **Add category; rename category** | **Fail** BUG-02 | **Fail** BUG-02 |
| New user; edit user | Pass | Pass |
| List, page 2 with filters; with values not sent; asset shown on the map | Pass | Pass |
| Dashboard, categories, users page 2, details | Pass | Pass |
| Change password, access denied, session ended | Pass | Pass |

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · steps 1–7, by Claude, in Edge driven by a script. Step 4 fails, all others pass | Fail | BUG-02 |
| 2026-12-29 | the fixes of BUG-02 to BUG-08 on 175e808 · step 4 again: add and rename, both directions, also by keyboard and after a refused save. Address and names stay | Pass | — |

## Observed, not a failure
- After a refused form, the switch keeps the typed values, but the error messages are gone until the next save, because the page is opened again (D-014).
- While a confirmation dialog is open (delete, nearby assets, reset password), the switch behind it cannot be used. The user closes the dialog first, and the form behind it keeps its values.
