# T-17 notes — Bilingual completeness check on every screen
Task: [T-17](../04-planning/T-17-bilingual-completeness-check.md) · Features: F-11 · Decisions: D-014 (no new decision)
Date: 2026-12-29 · Build checked: cf2df09 · Tests: TC-67 to TC-70 · Bugs: BUG-02 to BUG-08

This task checks and records. No product code was changed.

## Result
Every screen was checked in Arabic and in English: 126 states in each language, each with a screenshot that was looked at. **No untranslated text of the system was found.** Seven bugs were found:

| Bug | Severity | In short | Built by |
|---|---|---|---|
| [BUG-02](../06-testing/BUG-02-category-dialog-blocks-language-switch.md) | Major | The category form covers the language switch; a click there loses the typed names | T-09 |
| [BUG-03](../06-testing/BUG-03-no-page-for-unknown-address.md) | Major | An unknown address or an expired form shows the browser's own page | T-02 |
| [BUG-04](../06-testing/BUG-04-usernames-reordered-in-arabic.md) | Major | In Arabic, a username that starts with a digit is shown in the wrong order | T-08 |
| [BUG-05](../06-testing/BUG-05-mixed-text-in-name-and-notes.md) | Major | Mixed names and notes are scrambled in the asset form and the notes | T-12 (also T-11, T-14) |
| [BUG-06](../06-testing/BUG-06-category-names-direction-in-list.md) | Minor | A mixed Arabic category name is in the wrong order in the English list | T-09 |
| [BUG-07](../06-testing/BUG-07-map-credit-order-in-arabic.md) | Minor | The © sign of the map credit is on the wrong side in Arabic | T-11 |
| [BUG-08](../06-testing/BUG-08-calendar-weekdays-touch-in-arabic.md) | Minor | Two names of days touch in the Arabic calendar | T-10 |

The results per screen and language are in [TC-67](../06-testing/TC-67-every-screen-in-both-languages.md) (texts and direction), [TC-68](../06-testing/TC-68-language-switch-keeps-the-work.md) (language switch), [TC-69](../06-testing/TC-69-first-language-categories-and-dates.md) (first language, categories, dates) and [TC-70](../06-testing/TC-70-mixed-arabic-and-english-text.md) (mixed text). TC-69 passes. The other three fail until their bugs are fixed.

## How it was checked
- A separate Docker project with the 10,000 synthetic assets, and once with an empty database. For the session warning, the app ran once with a timeout of 50 seconds.
- Edge was driven by a script. In each state it read the visible texts, page title, `title`, `aria-label`, `alt`, placeholders and field values, and marked each text in the other language. Every mark was then read: all are data of users, file names or the allowed words of TC-67.
- To see whether a message was missed, the texts of both `SharedResource` files were compared with the texts that were seen: 302 of 314. The other 12 are listed in TC-67.
- The states that a normal click cannot reach were made on purpose: a form sent past the browser's checks, a damaged photo, a colleague who saves or deletes first, blocked requests.

## Verification (2026-12-29)
- Full test suite: 596 of 596 pass, with TC-36 and TC-60 run alone. TC-08 alone: 5 of 5.
- `trace-check.cs --strict` and `check-ui.mjs` pass.

## Open
- **Fix the bugs**, then run the failed steps again. BUG-02 and BUG-03 add something to a screen, so they need the user's approval first. BUG-04 to BUG-07 are small changes of direction.
- **T-18, by a person:** a real phone, zoom, contrast and a screen reader. The names that a screen reader hears were checked for language only.
- An Arabic speaker of the client should read the texts once for style. This check looks for missing and wrong-language text, not for wording.
