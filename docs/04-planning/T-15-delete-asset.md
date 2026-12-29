# T-15 — Delete an asset (soft delete)
Status: Done (2026-12-29) · Notes: [T-15 implementation](../05-implementation/T-15-delete-asset.md) · Tests: TC-54 to TC-57
Features: F-06
Decisions: D-010
Size: S · Week 5 · Depends on: T-11

## What
- Delete action from the details page and the list. A confirmation dialog names the asset number and name (`asset-delete.html`).
- The delete sets `is_deleted` and `deleted_at`.
- The global filter then hides the asset everywhere.

## Recommended approach and why
- **Approach.** A soft delete through one flag and one global query filter, set up in T-04. No separate archive table.
- **Why it suits the business.**
  - The client wants deleted assets kept on record but hidden everywhere, and never restorable through the interface (Q-09, Q-33).
  - One global filter makes "hidden everywhere" true for every current and future query.
- **Rejected alternative.** Moving rows to an archive table. It complicates BR-2 (unique numbers across both tables) and BR-8 (category use).

## Done when
- [ ] All F-06 acceptance criteria pass, including the language and AX criteria (focus moves into the dialog and back). **Open:** AC-03, the nearby warning, comes with T-13. In AC-02 and AC-07, the dashboard counts come with T-16. AC-12 needs a person with a real phone and real zoom (T-18). The other 8 criteria pass.
- [ ] Tests (**open:** the dashboard is tested in T-16 and the nearby check in T-13, each with a deleted asset; the rest pass):
  - a deleted asset is absent from the list, map points, search, dashboard and nearby check;
  - its number is never reused;
  - its category still cannot be deleted.
