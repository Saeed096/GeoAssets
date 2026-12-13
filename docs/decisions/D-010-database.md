# D-010 — Database: PostgreSQL 18 with PostGIS
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001 (whole stack); D-008; D-011; F-02..F-10, F-13, F-14

## Context
The database stores users, categories and assets.

- **Asset numbers:** unique, including deleted assets (BR-2).
- **Soft delete:** deleted assets are kept on record (BR-5).
- **Location:** one point per asset (A-12).
- **Spatial checks:**
  - a point must be inside the Kingdom (BR-3);
  - the nearby check finds active assets of the same category within 10 m, inclusive (BR-4, F-07).
- **Query speed:** search, filters and counts over 10,000 assets must finish within 2 s (F-09, F-10, F-14).
- **Growth:** volume growth has no ceiling (Q-25). The future proposals may add areas and lines (FP-08, FP-10) and several organizations (FP-12).

## Options considered
### Option A — PostgreSQL 18 + PostGIS
- Pros:
  - **Support:** PostgreSQL 18 was released 2025-09-25 and is supported for 5 years ([PostgreSQL versioning](https://www.postgresql.org/support/versioning), checked 2026-12-13).
  - **10 m check:** PostGIS 3.7 `ST_DWithin(geography, geography, distance_meters, use_spheroid = true)` does it in metres on the spheroid ([PostGIS manual](https://postgis.net/docs/manual-3.7/en/ST_DWithin.html), checked 2026-12-13).
  - **Inside-Kingdom check:** `ST_Covers` against the boundary polygon.
  - **Later needs:** functions for later scale, such as vector tiles (`ST_AsMVT`), plus lines and areas.
  - **Licence and portability:** open licence; works with .NET or Java.
- Cons:
  - Less familiar admin tooling than SQL Server for some .NET teams (assumption).
### Option B — SQL Server 2025 (`geography`)
- Pros:
  - **.NET fit:** well known by .NET developers; EF maps spatial types to `geography` by default ([EF Core SQL Server spatial](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/spatial), checked 2026-12-13).
  - **Budget:** the budget allows the paid editions.
- Cons:
  - **Express limits:** Express is free with a 50 GB database limit but a buffer pool limited to 1,410 MB (third-party source, [pbxscience](https://pbxscience.com/sql-server-2025-express-raises-the-database-size-limit-from-10-gb-to-50-gb/); not confirmed on Microsoft's table).
  - **Licence cost:** Standard needs a paid licence.
  - **Spatial depth:** fewer spatial functions than PostGIS.
  - **Units unverified:** that `STDistance` returns metres comes from general knowledge, not a checked source.
### Option C — SQLite + SpatiaLite
- Pros:
  - One file, with no database server.
  - Enough for 10,000 rows.
- Cons:
  - **Linux setup risk:** native-library and PROJ incompatibilities on Linux.
  - **SRID default:** the default SRID is 0 unless set ([EF Core SQLite spatial](https://learn.microsoft.com/ef/core/providers/sqlite/spatial), checked 2026-12-13).
  - **Security:** no database roles.
  - **Growth:** a poor fit for growth and multi-organization (FP-12).

## Criteria and comparison (weights from D-001; C3, C4 and C6 do not apply, so the total weight is 72)
| Criterion (weight) | A PostGIS | B SQL Server | C SpatiaLite | Why |
|---|---|---|---|---|
| C1 Spatial fit (20) | 5 | 4 | 3 | PostGIS has the widest function set. SpatiaLite has SRID and unit pitfalls. |
| C2 Skills (15) | 4 | 5 | 3 | SQL Server is the most familiar to a .NET developer. |
| C5 Maturity (10) | 5 | 5 | 3 | |
| C7 Licence, cost (8) | 5 | 3 | 5 | SQL Server Express caps memory; Standard costs money. |
| C8 Security (7) | 4 | 5 | 3 | Both servers have roles and TLS. SQLite has neither. |
| C9 Deployment (6) | 5 | 4 | 3 | The PostGIS image is one container. SpatiaLite has native-library issues on Linux. |
| C10 POC size (6) | 5 | 4 | 5 | |
| **Weighted score** | **4.69** | **4.33** | **3.39** | |

## Decision
Use PostgreSQL 18 with PostGIS:
- asset locations as `geography(Point, 4326)` with a GiST index;
- the Kingdom boundary as a polygon table;
- the BR-3 check with `ST_Covers`;
- the BR-4 check with `ST_DWithin` (10 m, inclusive).

## Rationale (why it beats each alternative)
- **Against SQL Server.** The two are close: SQL Server wins on familiarity. The tie-breakers:
  - PostGIS's richer spatial functions for the future proposals (areas, lines, tiles).
  - No licence or memory cap.
  - It works whichever backend language is used.
- **Against SpatiaLite.** Its simplicity does not outweigh the unit and SRID pitfalls on the one rule that must be exact (10 m), or its weak growth path.

## Consequences
- **Trade-offs:**
  - Paid SQL Server support and tooling are not used.
  - The developer must learn PostGIS functions.
- **Follow-up (phase 04):**
  - Run the schema and spatial checks as EF migrations.
  - Load the boundary data (D-001, open point 2).
  - Generate synthetic data inside the Kingdom (F-14).
  - Generate asset numbers from a database sequence, so numbers are never reused (BR-2).
- **Risks:**
  - An inaccurate boundary near the coast or border gives wrong inside or outside answers. Test with prepared points (phase 06).
- **Revisit if:**
  - the client's operations team mandates SQL Server or Oracle;
  - the chosen in-Kingdom host offers no managed PostgreSQL with PostGIS (not verified).
