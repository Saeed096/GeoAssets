# TC-39 — The asset details page
Criteria: F-08.AC-06, F-08.AC-07, F-08.AC-08 (partial), F-08.AC-09 (partial), F-08.AC-10 (partial), F-09.AC-05, F-03.AC-07 (partial), F-01.AC-09 (partial) · Task: T-11 · Kind: Automated (`AssetDetailsPageTests`, trait `TC=TC-39`)
Languages / devices: AR + EN · not device-dependent

Why partial: the administrator's Edit and Delete come with T-14 and T-15 (F-08.AC-08); here only "a viewer sees neither" is proved. The markers are seen in TC-42 (AC-09, AC-10). The asset form and the dashboard also show categories (F-03.AC-07).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-39"`; Docker must be running).
1. Number, name, category, status, Saudi registration day, location, notes and photo are shown, with the structure of `asset-details-viewer.html`. Typed text is shown as typed, also when it holds HTML.
2. An English name or note on the Arabic page stays on the reading side.
3. Without notes or a photo, their places are left out.
4. In English every label, the category and the status are English. The status has a text and an icon.
5. The name in the list opens the details. "Back" returns to the same search, filters and page. "Show on the map" keeps them too.
6. The page has a map with the place of this asset.
7. A deleted or unknown number answers 404, with a page that says what to do.
8. A guest is sent to the sign-in page. Administrators see the same details. A viewer sees no edit or delete (BR-1).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree · all steps, 17 tests | Pass | — |
