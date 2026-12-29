# T-17 notes — Bilingual completeness check on every screen
Task: [T-17](../04-planning/T-17-bilingual-completeness-check.md) · Features: F-11 · Decisions: D-014 (no new decision)
Date: 2026-12-29 · Build checked: cf2df09 · Tests: TC-67 to TC-70 · Bugs: BUG-02 to BUG-08

The task checks and records. The bugs it found were then fixed on the same day, at the user's request.

## Result
Every screen was checked in Arabic and in English: 126 states in each language, each with a screenshot that was looked at. **No untranslated text of the system was found.** Seven bugs were found, and **all seven are fixed**:

| Bug | Severity | In short | Built by |
|---|---|---|---|
| [BUG-02](../06-testing/BUG-02-category-dialog-blocks-language-switch.md) | Major | The category form covers the language switch; a click there loses the typed names | T-09 |
| [BUG-03](../06-testing/BUG-03-no-page-for-unknown-address.md) | Major | An unknown address or an expired form shows the browser's own page | T-02 |
| [BUG-04](../06-testing/BUG-04-usernames-reordered-in-arabic.md) | Major | In Arabic, a username that starts with a digit is shown in the wrong order | T-08 |
| [BUG-05](../06-testing/BUG-05-mixed-text-in-name-and-notes.md) | Major | Mixed names and notes are scrambled in the asset form and the notes | T-12 (also T-11, T-14) |
| [BUG-06](../06-testing/BUG-06-category-names-direction-in-list.md) | Minor | A mixed Arabic category name is in the wrong order in the English list | T-09 |
| [BUG-07](../06-testing/BUG-07-map-credit-order-in-arabic.md) | Minor | The © sign of the map credit is on the wrong side in Arabic | T-11 |
| [BUG-08](../06-testing/BUG-08-calendar-weekdays-touch-in-arabic.md) | Minor | Two names of days touch in the Arabic calendar | T-10 |

The results per screen and language are in [TC-67](../06-testing/TC-67-every-screen-in-both-languages.md) (texts and direction), [TC-68](../06-testing/TC-68-language-switch-keeps-the-work.md) (language switch), [TC-69](../06-testing/TC-69-first-language-categories-and-dates.md) (first language, categories, dates) and [TC-70](../06-testing/TC-70-mixed-arabic-and-english-text.md) (mixed text). TC-69 passed at once. The other three failed first and pass after the fixes.

## The fixes
Each BUG file says what was changed and why. In short:
- **BUG-02:** a language switch inside the category dialog.
- **BUG-03:** the existing error page now also answers an unknown address and an expired form. Scripts, photos and map files are not affected.
- **BUG-04:** invisible isolate characters around the username in the texts. Keep them when a text is edited; in the resource files they are written as `&#x2068;` and `&#x2069;`.
- **BUG-05, BUG-08:** two rules in `assets.css`. **BUG-06, BUG-07:** the direction in the markup.

The user approved the language switch in the category dialog and the two new error texts (unknown address, refused form) on 2026-12-29.

Tests: `tests/GeoAssets.Tests/Shared/Localization/BilingualScreensTests.cs`, 17 tests. They failed before the fixes, except the one that guards the answers to scripts. BUG-05 and BUG-08 can only be seen in a browser.

## How it was checked
- A separate Docker project with the 10,000 synthetic assets, and once with an empty database. For the session warning, the app ran once with a timeout of 50 seconds.
- Edge was driven by a script. In each state it read the visible texts, page title, `title`, `aria-label`, `alt`, placeholders and field values, and marked each text in the other language. Every mark was then read: all are data of users, file names or the allowed words of TC-67.
- To see whether a message was missed, the texts of both `SharedResource` files were compared with the texts that were seen: 302 of 314. The other 12 are listed in TC-67.
- The states that a normal click cannot reach were made on purpose: a form sent past the browser's checks, a damaged photo, a colleague who saves or deletes first, blocked requests.

## Verification (2026-12-29)
- The failed steps of TC-67, TC-68 and TC-70 were run again in both languages on a new Docker build, and pass. The full walk of 126 states was not repeated, only the changed screens.
- Full test suite after the fixes: 613 of 613 pass, with TC-36 and TC-60 run alone (before: 596 of 596).
- `trace-check.cs --strict` and `check-ui.mjs` pass.

## Open
- **T-18, by a person:** a real phone, zoom, contrast and a screen reader. The names that a screen reader hears were checked for language only.
- An Arabic speaker of the client should read the texts once for style. This check looks for missing and wrong-language text, not for wording. The six new texts of the error page are part of that.
