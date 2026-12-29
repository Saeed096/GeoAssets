# TC-44 — The registration form and its checks
Criteria: F-04.AC-01, F-04.AC-02, F-04.AC-03, F-04.AC-04, F-04.AC-05, F-04.AC-07, F-04.AC-11, F-04.AC-14 (partial), F-04.AC-18 (partial), F-04.AC-21 (partial), F-04.AC-22 · Task: T-12 · Kind: Automated (`RegisterAssetTests`, trait `TC=TC-44`)
Languages / devices: AR + EN

Why partial: the dashboard counts of AC-14 come with T-16. Layout direction, and the messages that the browser shows, are checked in TC-49.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-44"`; Docker must be running).
1. `/assets/new` has the parts of the prototype. Every label belongs to a field, and the four mandatory fields are marked. There is no field for coordinates, a number or a date.
2. Categories are in the order of the interface language. With no category at all, the form leads to the categories page.
3. A correct form is saved with exactly the entered values. The page of the asset opens and shows, once, the number and the date.
4. The new asset is in the list and among the map points.
5. A missing or wrong name, category, status, location or note is refused. The message is at its field, a summary links to the field, and nothing is saved. An empty form names all four mandatory fields.
6. A refused form keeps what was entered, and asks for the photo again.
7. A name of 100 characters and notes of 1,000 characters, with new lines, are saved. Texts keep their spaces, signs and markup, and a name may repeat.
8. A category that another administrator deletes during the save gives a message, not an error page.
9. In English, the form, each message and the notice have no Arabic text and no missing text.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree · all steps | Pass | — |
