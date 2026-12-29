# TC-35 — The asset list page
Criteria: F-09.AC-01, F-09.AC-03, F-09.AC-09, F-09.AC-10, F-09.AC-13, F-09.AC-14, F-09.AC-16, F-09.AC-18, F-09.AC-19, F-03.AC-07 (partial), F-03.AC-08 (partial), F-01.AC-09 (partial) · Task: T-10 · Kind: Automated (`AssetListPageTests`, trait `TC=TC-35`)
Languages / devices: AR + EN · not device-dependent

Why partial: the map details (T-11), the asset form (T-12, T-14) and the dashboard (T-16) also show categories (F-03). Viewers also reach the map, the details and the dashboard (F-01.AC-09; T-11, T-16).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-35"`; Docker must be running).
1. Viewers and administrators see the list. A guest is sent to the sign-in page.
2. A row shows number, name, category, status and the Saudi registration day. The name is shown exactly as typed, also when it holds HTML. The status is a text with an icon. The markup has the structure of `assets.html`.
3. Every field has a label. The categories in the filter follow the order of the interface language (BR-23 rule 10).
4. The form keeps what was asked. Each applied filter can be removed alone, and "Clear all" leads to every asset. The dates of the range are `<time>` elements, so NDS never cuts them.
5. No result is one whole sentence, as in `assets-empty.html`. With no asset at all, the table says so.
6. Pages of 25 keep the filter. A page number that is too high shows the last page.
7. A text that is not a date, and a range that ends before it starts, are explained. What was typed stays in the field.
8. After the switch the page is fully in English, and the filter stays.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 81f0380 + T-10 working tree · all steps, 15 tests; full suite, 387 of 387 pass | Pass | — |
