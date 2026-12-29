# TC-50 — Which assets are nearby
Criteria: F-07.AC-02 (partial), F-07.AC-03, F-07.AC-04, F-07.AC-05 · Task: T-13 · Kind: Automated (`NearbyAssetsTests`, trait `TC=TC-50`)
Languages / devices: not language-dependent

Why partial: the query can leave out the edited asset. The edit page that uses this comes with T-14.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-50"`; Docker must be running). The database places each asset at its distance, in true metres. The answers come from the live check, which uses the same query as the save.
1. An asset at 9.9 m or at exactly 10 m is nearby; at 10.1 m it is not. This holds in five directions, in Riyadh, in the south and in the north.
2. The answer has the number, name, status and distance (one decimal), nearest first.
3. An asset of another category and a deleted asset are never nearby, even at 1 m.
4. The excluded asset is left out, and only that one.
5. Without a category, `nearby` is `null`, not an empty list.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | f706369 + T-13 working tree · all steps | Pass | — |
