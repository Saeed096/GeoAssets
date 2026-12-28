# T-04 implementation notes — Database schema, indexes and the Kingdom boundary
Task: [T-04](../04-planning/T-04-database-schema-and-boundary.md) · Features: F-02, F-03, F-04, F-07, F-09, F-10 · Decisions: D-010, D-012, D-018 (no new decision)
Date: 2026-12-28 · Tests: [TC-11](../06-testing/TC-11-search-normalization.md), [TC-12](../06-testing/TC-12-database-data-rules.md), [TC-13](../06-testing/TC-13-kingdom-boundary.md)

## What was built
| Item | Where | Serves |
|---|---|---|
| Tables `users`, `categories`, `assets`, `kingdom_boundary`, with their constraints, indexes and the asset-number sequence, in one migration | `Shared/Data/GeoAssetsDbContext.cs`, `Shared/Data/Entities/`, `Shared/Data/Migrations/*_CoreTables.cs` | [Data model](../03-design/data-model.md) |
| Soft delete: a global query filter hides deleted assets | `GeoAssetsDbContext.cs`, `Asset.MarkDeleted` | BR-5 |
| Search copy of the name: one shared function, filled whenever the name is set | `Shared/Text/SearchText.cs`, `Entities/Asset.cs` | BR-23 |
| Boundary file, with its licence notice | `Shared/Data/Boundary/` | D-018, BR-3 |
| Boundary loader: runs after the migrations, only when the table is empty | `Shared/Data/KingdomBoundaryLoader.cs`, `DatabaseSetup.cs` | D-018 |
| Tool that makes the boundary file from OpenStreetMap | `tools/kingdom-boundary.cs` | D-018 |

## How to use it
| What | Command (repository root) |
|---|---|
| Tests of this task | `dotnet test -- --filter-trait "TC=TC-12"` (and TC-11, TC-13) |
| Make the boundary file again | `dotnet run tools/kingdom-boundary.cs -- 2026-12-27` |
| Use an official file later | Set `Database:KingdomBoundaryFile` to a GeoJSON feature with `properties.source`, delete the row in `kingdom_boundary`, and restart |

## Choices made inside the decisions (no new D-xxx needed)
- **The boundary file is in the repository.** The app starts without internet access, and every environment uses the same line.
- **The snapshot is 2026-12-27.** T-05 must cut the basemap from the Protomaps build of the same date (`20261227`), as D-018 asks.
- **Points every 2 km at most on long segments.** The database joins two points by the shortest path on the globe, but the map draws a straight line. The longest original segment is 87 km, so without extra points the check and the drawn border would differ.
- **A missing or invalid boundary file stops the start.** Otherwise every location check would be wrong.

## Comparison with the GEOSA official map
**Reference:** the [GEOSA official map](https://geosa.gov.sa/en/About/Pages/OfficialSaudiMap.aspx), 1:2,000,000, Edition 1, 2026, downloaded as PDF on 2026-12-28.

**Method:** the PDF has no usable coordinates. The map projection was estimated from its grid, then the map was aligned on known towns, and our line was drawn on top.
- A grid-only alignment was about 30 km off the towns, so it was not used.
- 12 of 13 towns fit within 5 km. Dawmat al-Jandal was 18 km off and was left out; the cause was not investigated.
- The town coordinates are approximate, entered from general knowledge. A difference smaller than about 5 km would not be seen.
- The comparison picture is not in the repository, because the map is GEOSA's copyright.

| Part | Result |
|---|---|
| Land borders with Jordan, Iraq, Kuwait, Qatar, the UAE, Oman and Yemen | No visible difference |
| Zone divided with Kuwait | Both show the dividing line. GEOSA also draws the limits of the zone; ours does not |
| Gulf of Aqaba, and the sea next to Bahrain | No visible difference. Tiran and Sanafir are inside in both |
| **Open Red Sea and Gulf** | **Different.** Our line is the edge of the territorial sea. GEOSA also draws maritime boundaries further out, in places by tens of kilometres |

**Effect:** a point in open sea between the two lines is refused. D-018 chose the territorial sea, and Q-38 set no rule for marine assets, so nothing was changed. If the client has offshore assets that far out, the boundary source must be revisited.

## Deviations from the plan
None.

## Verification (2026-12-28)
- Full test suite: 119 of 119 pass (63 earlier tests, TC-11: 19, TC-12: 9, TC-13: 28).
- Docker, separate project and empty volumes: both migrations applied in one start; tables, indexes, sequence and `pg_trgm` present; one boundary row; `/health` Healthy. After a restart the boundary was not loaded again. The test copy was removed.
- Boundary tool: a new download gave a file identical to the first one.

## Follow-ups for later tasks (not done here)
- **T-05:** use the `20261227` basemap build. How long it stays online was not checked.
- **T-06:** the database sets `registered_at`, and the code cannot change it. Synthetic data with spread-out dates needs its own way to set it.
- **T-07:** the container warns that ASP.NET Core data-protection keys are kept inside the container. They are lost when it is recreated, which would sign users out.
- **T-19:** D-018 says we publish no derived database. The boundary file is now in a public repository, so it is redistributed. The ODbL notice is next to the file; the licence review must confirm this is enough.
- **T-21:** state the difference at sea in the demo notes.
- **Data model:** the `kingdom_boundary` section still says "the Kingdom's land area" and has a repeated line. D-018 and the code include the territorial sea.
