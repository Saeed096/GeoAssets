# TC-51 — The nearby warning when an asset is registered
Criteria: F-07.AC-01, F-07.AC-03, F-07.AC-04, F-07.AC-05, F-07.AC-06, F-07.AC-07, F-07.AC-08 (partial), F-07.AC-10, F-07.AC-11, F-04.AC-15 · Task: T-13 · Kind: Automated (`NearbyWarningTests`, trait `TC=TC-51`)
Languages / devices: AR + EN

Why partial: layout direction is checked in TC-52.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-51"`; Docker must be running). The live check is never called: the save alone must warn.
1. With an asset of the same category at 9.9 m or 10 m, the save shows the warning, and no asset or photo is saved. At 10.1 m the asset is saved without a warning.
2. Another category and a deleted asset do not warn.
3. The warning has the parts of the prototype: the count, the category, both choices, and each asset with number, name, status (colour, icon and text) and distance. It opens with the page.
4. The form behind it keeps what was entered. If a photo was sent, the warning and the photo field both say that it must be chosen again.
5. "Save anyway" saves, with the photo, and asks for no reason.
6. "Save anyway" skips no other check: a wrong name, status, category, location or photo is still refused. A form with a mistake shows the mistake, not the warning.
7. A viewer and a guest who send "Save anyway" are refused.
8. The form has no setting for the 10 m.
9. In English, the warning has no Arabic text and no missing text.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-13 working tree · all steps | Pass | — |
