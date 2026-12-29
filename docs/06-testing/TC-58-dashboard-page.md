# TC-58 — The dashboard shows the three counts, to both roles and in both languages
Criteria: F-10.AC-01, F-10.AC-02, F-10.AC-03, F-10.AC-08, F-10.AC-09, F-03.AC-07 (partial), F-03.AC-08 (partial), F-01.AC-09 (partial) · Task: T-16 · Kind: Automated (`DashboardPageTests`, trait `TC=TC-58`)
Languages / devices: AR + EN · not device-dependent

Why partial: the asset form also shows categories (F-03; T-12, T-14). The other pages that viewers reach are in TC-35, TC-38 and TC-39 (F-01.AC-09).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-58"`; Docker must be running). Each step has a database of its own.
1. A viewer and an administrator open `/` and read the same counts. A guest is sent to sign-in and sees no name or number.
2. The heading, the four cards and the table have the same structure as `docs/03-design/ui/dashboard.html`.
3. The total, every status and every category each have a name and a number (AX-3). A status or category without assets shows 0. "Out of service" assets are counted (BR-6).
4. Arabic is right-to-left and English left-to-right. The title, the texts, the status names and the category names follow the language, and the categories are in the alphabetical order of that language.
5. An empty system shows zeros and the sentence "No categories yet.", in both languages.
6. A category name with HTML marks is shown as text.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-16 working tree · all steps | Pass | — |
