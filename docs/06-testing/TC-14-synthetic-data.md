# TC-14 — The synthetic data is complete, valid, marked and repeatable
Criteria: F-14.AC-01, F-14.AC-02, F-14.AC-03, F-13.AC-11 (partial) · Task: T-06 · Kind: Automated (`SyntheticDataTests`, `SyntheticDataAgainTests`, trait `TC=TC-14`), plus two manual checks
Languages / devices: Arabic and English names · not device-dependent

Why partial: F-13.AC-11 (only synthetic data is used) also covers what is entered by hand; T-19 and T-21 check that.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-14"`; Docker must be running).
1. The load gives 10,000 active assets, 10 administrators and 40 viewers. The accounts accept the password from the file, and it is not in the logs.
2. Every name is 1 to 100 characters, every note is at most 1,000, and every asset is inside the Kingdom by the BR-3 query (`ST_Covers`).
3. The assets cover all categories, all three statuses, both languages, and the north, south, east and west of the Kingdom. Some have notes. Some have a photo, and each photo file exists.
4. Every asset is marked `is_synthetic` and its name ends with «(تجريبي)» or "(Test)". Every account name starts with `synthetic-`.
5. The prepared pairs are 9.9 m, 10 m and 10.1 m apart. The first two find their partner within 10 m, the third does not, from both sides (BR-4).
6. Running again after an asset is deleted and another is changed gives exactly the same assets with the same numbers. A real asset and a real account are not touched. Without a password file, the synthetic accounts are deactivated.

Manual:

7. In Docker, run the command twice on an empty database (see the [T-06 notes](../05-implementation/T-06-synthetic-data.md)). Expected: exit code 0 and the same data both times.
8. Compare all points with a land outline. Expected: no asset stands in the sea.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | dd91041 + T-06 working tree · steps 1–6; full suite, 127 of 127 pass; this TC: 8 | Pass | — |
| 2026-12-28 | dd91041 + T-06 working tree · step 7, Docker Desktop, separate project: exit 0 twice, same fingerprint of all assets. Step 8: 0 of 10,000 points outside the Natural Earth 1:10m land outline | Pass | — |
