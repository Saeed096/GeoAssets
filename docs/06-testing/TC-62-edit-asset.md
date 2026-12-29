# TC-62 — Editing an asset and its status
Criteria: F-05.AC-01, F-05.AC-02, F-05.AC-03, F-05.AC-04, F-05.AC-08, F-05.AC-09, F-05.AC-11 (partial), F-05.AC-13, F-05.AC-14, F-08.AC-08 · Task: T-14 · Kind: Automated (`EditAssetTests`, trait `TC=TC-62`)
Languages / devices: AR + EN

Why partial: layout direction is checked in TC-66. The way from a map marker to the details, and so to Edit, is also checked there.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-62"`; Docker must be running).
1. The details page (before Delete) and each row of the list lead to the edit page. The place in the list is kept there, on cancel and after the save.
2. The page has the parts of the prototype. It holds the saved values, with every digit of the location. The number and the date are read-only.
3. After the save, the details show a message once. The details, the list, the search, the map points and the dashboard show the new values only.
4. A crafted request with other numbers, dates and flags, in the form and in the address, changes none of them, and changes no other asset.
5. "Out of service" keeps the asset in the list, on the map and in the dashboard total. Only the status counts change.
6. A missing or wrong name, category, status, location or note is explained at its field, and nothing changes. The filter in the address, which uses the same names, never fills a missing field.
7. In English, the form and the messages have no Arabic text and no missing text.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 0ae2934 + T-14 working tree · all steps | Pass | — |
