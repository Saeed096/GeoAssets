# TC-16 — The test map shows the active assets on the Kingdom basemap
Criteria: F-08.AC-01 (partial), F-08.AC-02 (partial), F-08.AC-03 (partial), F-08.AC-05 (partial), F-08.AC-09 (partial) · Task: T-05 · Kind: Manual
Languages / devices: AR + EN · computer

**Closed on 2026-12-29:** T-11 removed the test page `/dev/map-check` and its automated tests. The real map is checked by TC-38, TC-41 and TC-42. The results below stay as the record of T-05.

Why partial: this was the Development test page.

## Steps and expected result
Automated until T-11 (`MapCheckTests`).
1. The points are the active assets only (BR-5), with number, status and saved location, compressed.
2. The boundary shown is the one the location check uses.
3. The basemap file is read in parts.
4. Page texts and legend follow the language.

Since T-07 the page and its data need sign-in.

Manual, on `/dev/map-check` with the synthetic data:

5. The whole Kingdom is shown, with counts that group close assets. Zoomed in, each status has its own marker sign.
6. Arabic labels are joined and read from right to left, at country, town and street level.
7. The basemap's land border follows the check boundary («إظهار حدود الفحص»).
8. In Jeddah, Yanbu, Jubail, Dammam and Jazan no asset is in the sea.
9. No place name outside the Kingdom is shown. Seas keep their names, in the page language, and the English map says "Arabian Gulf" (D-030).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 7486d3b + T-05 working tree · steps 1–4 | Pass | — |
| 2026-12-28 | 7486d3b + T-05 working tree · steps 5–8, Edge 159 driven by a script, pictures looked at by Claude. Land border within 6 m. The numbers and the remarks (sea border, Jubail basins, names) are in the [T-05 notes](../05-implementation/T-05-map-risk-spike.md) | Pass | — |
| 2026-12-28 | 7486d3b + T-05 working tree · step 9 (Kingdom, Gulf, Gulf of Aqaba and Riyadh views in Arabic; Kingdom and Gulf views in English), pictures looked at by Claude | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
