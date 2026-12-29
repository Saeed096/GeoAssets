# TC-31 — The category rules hold on the server (BR-7, BR-8)
Criteria: F-03.AC-03, F-03.AC-04, F-03.AC-05, F-03.AC-06 · Task: T-09 · Kind: Automated (`CategoryRulesTests`, trait `TC=TC-31`)
Languages / devices: AR (the English texts are in TC-30) · not device-dependent

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-31"`; Docker must be running).
1. BR-7: a name that exists in the same language is refused next to its field, on add and on rename. English letter case and spaces around the name do not matter. When both names exist, both fields say so.
2. BR-7: the same text may appear once in each language, also in the two names of one category.
3. A rename keeps the assets in their category. Changing only the letter case of the category's own name is allowed.
4. A category that no asset ever used is deleted, with a message.
5. BR-8: a category used by an active asset, or only by a deleted asset, is not deleted. The message names the category and suggests a rename.
6. Simultaneous requests: the other request has saved but not committed, so the check passes and the database refuses. The user gets the same messages as in steps 1 and 5, not an error page:
   - a delete while an asset is being added to the category;
   - an add or a rename while another request saves the same Arabic or English name.
7. A category that another administrator deleted (open the form, rename, delete, or deleted during the rename) leads to the list with a message.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | e7a54b6 + T-09 working tree · all steps; full suite, 309 of 309 pass | Pass | — |
