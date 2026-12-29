# TC-30 — The category list and the add and rename forms
Criteria: F-03.AC-01, F-03.AC-02, F-03.AC-04 (partial), F-03.AC-07 (partial), F-03.AC-08 (partial), F-03.AC-10, F-03.AC-12 · Task: T-09 · Kind: Automated (`CategoryPagesTests`, trait `TC=TC-30`)
Languages / devices: AR + EN · not device-dependent

Why partial: TC-31 proves that assets keep their category (AC-04). The other screens that show categories come later: the list filter in T-10, the map details in T-11, the asset form in T-12 and T-14, the dashboard in T-16 (AC-07, AC-08).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-30"`; Docker must be running).
1. The list shows both names. The heading, the rows and the form dialog have the same structure as `categories.html` and `category-form.html`.
2. BR-23 rule 10: in Arabic the list is sorted by the Arabic names, in English by the English names. The order is that of the language, not of the character codes: أ, إ and ا are one letter, آ comes first as in dictionaries, and "apple stands" comes before "Bridges".
3. With no category, the table says so.
4. The add and rename forms open as a dialog over the list. Closing the dialog leads to `/categories`.
5. Adding a category shows a message once. Spaces around the names are removed.
6. A missing name, a name of spaces only, and a name of 101 letters are explained next to their field, on add and on rename. Nothing is saved, and the focus goes to that field. 100 letters are accepted.
7. After the switch, every page and message is in English: the list, both forms, each refusal and the success message. Only the Arabic names themselves stay Arabic.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | e7a54b6 + T-09 working tree · all steps; full suite, 309 of 309 pass | Pass | — |
