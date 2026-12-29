# TC-64 — A new location, and the nearby warning on edit
Criteria: F-05.AC-06, F-05.AC-07, F-07.AC-02 · Task: T-14 · Kind: Automated (`EditLocationTests`, trait `TC=TC-64`)
Languages / devices: AR

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-64"`; Docker must be running). The live check is never called: the save alone must decide.
1. A new location outside the Kingdom is refused with the message at the field, also with "Save anyway".
2. With another asset 1 m away, a new name, status and note are saved without a warning. The location stays exactly the same.
3. A new location, or a new category, with an asset of that category within 10 m gives the warning, and nothing changes. The edited asset itself is not in the list. "Save anyway" saves.
4. An asset that moves about 1 m does not warn about itself.
5. The edit form gives the script the asset number; the registration form does not. The script then leaves the asset out of the live check (checked in TC-66).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 0ae2934 + T-14 working tree · all steps | Pass | — |
