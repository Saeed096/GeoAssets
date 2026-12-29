# T-16 — Dashboard (three counts)
Status: Done (2026-12-29) · Notes: [T-16 implementation](../05-implementation/T-16-dashboard.md) · Tests: TC-58 to TC-61
Features: F-10
Decisions: D-010
Size: S · Week 5 · Depends on: T-10

## What
Build `/` from `dashboard.html`. It shows:
- the total number of active assets;
- the count per category, including categories with zero assets;
- the count per status.

If a chart is shown, each value also has a text label and a number (AX-3).

## Recommended approach and why
- **Approach.** Three small `GROUP BY` queries over active assets, reading the same tables as the list. No cached or stored totals.
- **Why it suits the business.**
  - "Accurate indicators" is a success criterion.
  - Live counts always match the unfiltered list (an F-10 criterion).
  - With 10,000 rows and the partial index, they finish well under the 3 s target.
- **Rejected alternative.** Stored counters updated on every change. They are faster at very large scale, but they can drift from the real data, which is unnecessary risk at this size.

## Done when
- [ ] All F-10 acceptance criteria pass, including the language and AX criteria. **Open:** AC-06 after an edit or a delete through the page needs T-14 and T-15. AC-07 is measured finally in T-20: met on the computer (TC-83), the phone is open (TC-86). AC-11 needs a person with a real phone and real zoom (T-18). The other 8 criteria pass.
- [x] Test: the counts equal the unfiltered list totals after create, edit, status change and delete. The create goes through the form. The other changes are made in the database until T-14 and T-15 (TC-59).
