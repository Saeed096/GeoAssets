# TC-12 — The database itself refuses bad data
Criteria: F-02.AC-03 (partial), F-03.AC-03 (partial), F-03.AC-06 (partial), F-04.AC-07 (partial), F-04.AC-12 (partial), F-09.AC-09 (partial) · Task: T-04 · Kind: Automated (`SchemaRulesTests`, trait `TC=TC-12`)
Languages / devices: not device-dependent

Why partial: this proves the safety net in the database. The screens and their clear messages are tested with each feature (T-08, T-09, T-10, T-12). The deleted-asset steps also prepare F-06.AC-04 and F-06.AC-05, which T-15 tests.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-12"`; Docker must be running). The app starts on an empty PostGIS database, so the migrations run first.
1. The same username in another letter case is refused (BR-17).
2. The same category name in the same language is refused, also with extra outer spaces or another letter case (BR-7).
3. A category used only by a deleted asset cannot be deleted; an unused category can (BR-8).
4. The asset number comes from the sequence. After the first asset is deleted, the next one gets a higher number, and giving it the old number is refused (BR-2).
5. An unknown role or status is refused.
6. A deleted asset is hidden from normal queries, but its row is kept (BR-5).
7. The name is stored exactly as typed. Its search copy is filled, and follows a rename (BR-23).
8. A second save based on an old copy of the same asset is refused (data-model answer 4).
9. An account can be created inactive, and the registration time is set by the database (BR-13).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 4a9fb05 + T-04 working tree · full suite, 119 of 119 pass; this TC: 9 | Pass | — |
