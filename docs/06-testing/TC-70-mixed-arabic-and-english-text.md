# TC-70 — Mixed Arabic and English names and notes
Criteria: F-11.AC-06 · Task: T-17 · Kind: Manual, plus automated tests for the bugs found (`BilingualScreensTests`, trait `TC=TC-70`)
Languages / devices: AR + EN · computer (1280 × 800)

## Steps and expected result
Data: the names `مقعد Bench 12 - حديقة King Fahd (A/3)` and `Bench 12 - حديقة الملك فهد (A/3)`, notes of one Arabic and one English line, each with words of the other language, the category `كاميرات CCTV en` and the username `0-t17-ar`. Each text must read in the order of its own language, in both interface languages.
1. Asset name: list, details, delete dialog, nearby warning, and the field of the form.
2. Notes: details and the field of the form.
3. Category name: list, form and messages.
4. Username: list, edit page, dialogs and messages.

## Result per place (2026-12-29, build cf2df09)
This is the first check. After the fixes, every "Fail" below is "Pass" (see Results).

| Place | Arabic | English |
|---|---|---|
| Asset name in the list, details, dialogs, nearby warning | Pass | Pass |
| Asset name in the form | **Fail** BUG-05 | **Fail** BUG-05 |
| Notes in the form | **Fail** BUG-05 | **Fail** BUG-05 |
| Notes in the details, second line in the other language | **Fail** BUG-05 | **Fail** BUG-05 |
| Category name in the list | Pass | **Fail** BUG-06 |
| Category name in the form and messages | Pass | Pass |
| Username in the list | Pass | Pass |
| Username in titles, dialogs and messages | **Fail** BUG-04 | Pass |

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · steps 1–4, by Claude, in Edge driven by a script, from screenshots | Fail | BUG-04, BUG-05, BUG-06 |
| 2026-12-29 | the fixes of BUG-02 to BUG-08 on 175e808 · steps 1–4 again on every place that failed, in both languages | Pass | — |
