# T-13 — Nearby-asset warning (10 m)
Status: Done (2026-12-29) · Notes: [T-13 implementation](../05-implementation/T-13-nearby-asset-warning.md) · Tests: TC-50 to TC-52
Features: F-07
Decisions: D-010
Size: M · Week 5 · Depends on: T-12

## What
Build the nearby query (`ST_DWithin` 10 m, inclusive, same category, active, excluding the asset itself) with the distance from `ST_Distance` in SQL. Show it in the live check and on save:
- show the form again with the warning from `nearby-warning.html`, listing number, name, status and distance;
- let the admin choose "Save anyway" or "Go back".

Run it on create, and on edit only when the location or category changes.

## Recommended approach and why
- **Approach.** One SQL query in the database, on the `geography` type, so the distance is in true metres. Test it against the prepared 9.9 m / 10 m / 10.1 m pairs from T-06.
- **Why it suits the business.**
  - Reducing duplicate registration is a stated business goal (Q-02).
  - A wrong distance near 10 m would either hide real duplicates or annoy users with false warnings.
  - Distances computed in .NET would be in degrees, not metres (D-008).
- **Rejected alternative.** Blocking the save when a nearby asset exists. It is stricter, but the client chose warn-only (Q-13).

## Done when
- [ ] All F-07 acceptance criteria pass, including the language and AX criteria (focus moves to the warning). **Open:** AC-02, the check on edit, comes with the edit page (T-14). AC-12 needs a person with a real phone and real zoom (T-18). The other 10 criteria pass.
- [x] Tests:
  - 9.9 m and exactly 10 m warn, 10.1 m does not;
  - other categories and deleted assets never warn;
  - the asset itself is excluded on edit (tested in the query; the edit page is T-14).
