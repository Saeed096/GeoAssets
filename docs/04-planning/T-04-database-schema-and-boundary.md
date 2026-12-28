# T-04 — Database schema, indexes and the Kingdom boundary
Status: Done (2026-12-28) · Notes: [T-04 implementation](../05-implementation/T-04-database-schema-and-boundary.md) · Tests: TC-11, TC-12, TC-13
Features: F-02, F-03, F-04, F-07, F-09, F-10
Decisions: D-010, D-012, D-018
Size: M · Week 1–2 · Depends on: T-01

## What
- Create, as EF migrations, all tables, constraints, indexes and the asset-number sequence in [data-model.md](../03-design/data-model.md).
- Include `pg_trgm` and the normalized Arabic name column (design answer 1).
- Load the Kingdom boundary per D-018: the OSM country boundary from the same snapshot as the basemap, including the territorial sea. Verify the territorial sea is included, and compare the line visually with the GEOSA official map. (The client answered Q-37 on 2026-12-13: no client file; the source is our engineering choice.)
- Add a soft-delete global query filter.

## Recommended approach and why
- **Approach: put rules in the database where it can enforce them.** The database guards the rules with constraints:
  - unique normalized username and category names;
  - the `RESTRICT` foreign key;
  - the sequence for asset numbers;
  - check constraints on role and status.

  The service layer still gives the friendly messages.
- **Why it suits the business.**
  - "Data quality" is a success criterion. Constraints make bad data impossible even if a code path forgets a check.
  - The sequence guarantees BR-2 (a number is never reused).
- **Boundary.** Asking the client early matters because borders are sensitive. A wrong line would be seen in the demo, and wrong inside/outside answers would break BR-3.
- **Rejected alternative.** Checks in code only. It is simpler to write, but a single missed path breaks data quality.

## Done when
- [x] Migrations create the schema on an empty database in one step.
- [x] Tests prove the database itself refuses these:
  - a duplicate username in another letter case;
  - a duplicate category name in the same language;
  - deleting a used category;
  - a reused asset number.
- [x] `ST_Covers` returns true for prepared points inside the Kingdom (several regions) and false for points in neighbouring countries and at sea.
- [x] The boundary source, snapshot date and licence are stored in `kingdom_boundary.source`. The comparison with the GEOSA map is recorded, and any difference is reported to the user.
