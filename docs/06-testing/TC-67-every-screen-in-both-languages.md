# TC-67 — Every screen, message and edge state in Arabic and in English
Criteria: F-11.AC-04, F-11.AC-05 · Task: T-17 · Kind: Manual, plus automated tests for the bugs found (`BilingualScreensTests`, trait `TC=TC-67`)
Languages / devices: AR + EN · computer (1280 × 800); menus and the touch message of the map at phone size (375 × 812, emulated)

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets, and once with an empty database.
1. Run TC-08: no missing key, no empty text, and the NDS words are the same.
2. Open every page and bring up every message, error, confirmation and empty state, once in Arabic and once in English. On each: `lang` and `dir` are right, the page does not scroll sideways, and no visible text, page title, `title`, `aria-label`, `alt`, placeholder or map text is in the other language. Allowed: data typed by users, file names, `JPG`, `PNG`, `Ctrl`, `DD/MM/YYYY` and `© OpenStreetMap`.
3. Look at the screenshot of each state: menus, breadcrumbs, forms, tables, dialogs, pagination, calendar and map controls are mirrored in Arabic, and the texts are readable.
4. The browser asks only the application's own server.
5. An unknown address and an expired form also give a page of the system in the chosen language.

## Result per screen (2026-12-29, build cf2df09)
This is the first check. After the fixes, every "Fail" below is "Pass" (see Results).

"Pass" means steps 2 and 3 in that language.

| Screen | States checked | Arabic | English |
|---|---|---|---|
| Sign in | blank, empty (browser and server), password shown, wrong, deactivated account, too many attempts | Pass | Pass |
| Change password | blank, empty, too short (browser and server), same as the old one | Pass | Pass |
| Session | warning with the countdown, session ended (after a real timeout) | Pass | Pass |
| Access denied | viewer on an administrator's page | Pass | Pass |
| General error page `/Error` | guest, signed in | Pass | Pass |
| Unknown address, expired form | `/no-such-page`, `/assets/abc`, `/users/999999/edit`, form with an invalid token | **Fail** BUG-03 | **Fail** BUG-03 |
| Header and menus | user menu, phone header menu, phone side menu | Pass | Pass |
| Dashboard | administrator, viewer, without data, phone | Pass | Pass |
| Asset list | administrator, viewer, search, filters, page 2, none found, none yet, wrong date, reversed dates, delete dialog, deleted, already deleted | Pass | Pass |
| Filter menu and calendar | categories, statuses, dates, calendar, wrong date in the field | **Fail** BUG-08 | Pass |
| Map | groups, marker, one asset shown, scroll and touch messages, points not loaded, legend | **Fail** BUG-07 | Pass |
| Asset details | with and without photo and notes, saved, edited, not found, delete dialog | Pass | Pass |
| Register asset | blank, open category list, browser errors, server errors, too long, outside the Kingdom, location not checked, no categories yet | Pass | Pass |
| Photo in the form | chosen, wrong type, refused by the server, damaged, removed, replaced | Pass | Pass |
| Nearby warning | under the map, dialog from the browser, dialog from the server | Pass | Pass |
| Edit asset | saved values, browser errors, server errors, changed by a colleague | Pass | Pass |
| Categories | list, empty, added, renamed, deleted, in use, already deleted, delete dialog | Pass | Pass |
| Category form | add, rename, empty (browser and server), both names taken, too long | Pass | Pass |
| Users | list, page 2, created, saved, deactivated, reactivated, password reset, own account refused | Pass | Pass |
| User dialogs | deactivate, reactivate, reset password, password too short | Pass | Pass |
| User form | new, edit, own account, empty, too short, too long, reserved name, name taken | Pass | Pass |

Mixed text and usernames inside these screens are judged in TC-70, and the language switch in TC-68.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · step 1: TC-08, 5 of 5 pass | Pass | — |
| 2026-12-29 | cf2df09 · steps 2–5, by Claude, in Edge driven by a script: 126 states in each language, plus the 4 states of step 5; every screenshot was looked at. No untranslated text of the system. Step 3 fails for the calendar and the map credit in Arabic, step 5 in both languages | Fail | BUG-03, BUG-07, BUG-08 |
| 2026-12-29 | the fixes of BUG-02 to BUG-08 on 175e808 · steps 3 and 5 again in both languages, by Claude, in Edge driven by a script, from screenshots: map credit, calendar, `/no-such-page`, `/assets/abc`, `/users/999999/edit`, an expired form. Step 1 again: TC-08 passes. Steps 2 and 4 were repeated only on the changed screens | Pass | — |

## Not seen on a screen
302 of the 314 texts were seen in each language. The other 12 were checked by key only (TC-08):
- 9 general validation messages of the framework (`Validation.*`), because each form has its own messages;
- "At least one active administrator must remain" (`Users.LastAdministrator`), which needs two requests at the same moment;
- `Nds.form.clear_input`, used on the development page only;
- `Shell.Sections`, a label that was not visible in any checked state.

## Observed, not a failure
- When a required field is empty, a few NDS messages are general ("هذا الحقل مطلوب" / "This field is required"). They follow the language.
- In English the map shows place names in both languages, and some shops have a name in one language only. This is map data (D-011).
- After the server refuses a location outside the Kingdom, the line under the map says "No location picked yet" in both languages, although the marker is shown.
