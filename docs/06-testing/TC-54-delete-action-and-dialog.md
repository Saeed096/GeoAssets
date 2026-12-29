# TC-54 — Deleting an asset from its details or the list
Criteria: F-06.AC-01, F-06.AC-11, F-06.AC-09 (partial), F-08.AC-08 (partial) · Task: T-15 · Kind: Automated (`DeleteAssetTests`, trait `TC=TC-54`)
Languages / devices: AR + EN · not device-dependent

Why partial: the layout direction is seen in TC-57 (AC-09). The Edit action of the details comes with T-14 (F-08.AC-08).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-54"`; Docker must be running).
1. The details and each row of the list have a delete button for administrators. It opens a dialog that names the asset number and name, and says what will happen. A name that holds HTML is shown as typed. The icon button of a row says which asset it deletes.
2. In English the button, the dialog and both messages are English.
3. After the delete the user is on the list, with a message that is shown once. The record stays in the database, marked with the time, with its name and photo.
4. The same search, filters and page come back. When the deleted asset was the last one of the last page, the page before it is shown.
5. An asset that is already deleted, or a number that never existed, gives a message and the list, not an error page. The first delete time stays.
6. Two administrators delete at the same time: the second gets the message of step 5.
7. An asset that another request changes at the same moment is still deleted, and that change is kept.
8. Pressing the button twice shows only that the asset was deleted.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-15 working tree · all steps; full suite, 511 of 511 pass | Pass | — |
