# T-14 — Edit an asset and update its status
Status: Done (2026-12-29) · Notes: [T-14 implementation](../05-implementation/T-14-edit-asset.md) · Tests: TC-62 to TC-66
Features: F-05
Decisions: D-010, D-012, D-034
Size: M · Week 5 · Depends on: T-12, T-13

## What
- Build `/assets/{number}/edit` from `asset-edit.html`. It reuses the T-12 form parts.
- The number and the registration date are read-only.
- A photo can be replaced or removed, and the old file is deleted after save.
- The nearby check runs again only when the location or category changes.
- A concurrent edit is refused with a clear message (design answer 4, the `xmin` token).

## Recommended approach and why
- **Approach.** The same form component as registration, in edit mode, plus optimistic concurrency.
- **Why it suits the business.**
  - One form means one set of rules and one look, so there is less to test and nothing to drift.
  - Optimistic concurrency stops one administrator from silently overwriting another's change, which protects "data quality". Only the current status is kept (Q-06), so a lost update would be lost for good.
- **Rejected alternative.** A separate quick "change status" screen. It is handy, but it is a second path to the same data, and F-05 does not ask for it.

## Done when
- [ ] All F-05 acceptance criteria pass, including the language and AX criteria. **Open:** AC-15 needs a person with real zoom and a real phone, and a screen reader check of AC-12 and AC-13 is also in T-18. The other 14 criteria pass.
- [x] Tests:
  - number and date cannot be changed, even by a crafted request;
  - setting "Out of service" keeps the asset active and counted (BR-6);
  - the second of two concurrent saves is refused;
  - a replaced photo's old file is removed.
