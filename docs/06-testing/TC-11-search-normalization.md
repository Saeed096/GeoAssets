# TC-11 — Asset names are normalized for search by the BR-23 rules
Criteria: F-09.AC-08 (partial) · Task: T-04 · Kind: Automated (`SearchTextTests`, trait `TC=TC-11`)
Languages / devices: Arabic and English names · not device-dependent

Why partial: this proves the one shared function (`Shared/Text/SearchText.cs`). The search itself, which must apply it to the search text too, is built and tested in T-10.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-11"`, no database).
1. `TC11_Name_is_normalized_by_the_BR23_rules`: 16 examples of rules 1–5, 7 and 8, such as «أحمد» → «احمد», «مَدْرَسَةٌ» → «مدرسه», "King PARK" → "king park".
2. `TC11_Null_gives_an_empty_text`.
3. `TC11_Normalizing_twice_changes_nothing`.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 4a9fb05 + T-04 working tree · full suite, 119 of 119 pass; this TC: 19 | Pass | — |
