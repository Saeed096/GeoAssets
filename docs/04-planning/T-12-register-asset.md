# T-12 — Register an asset with map location picking and photo
Status: Done (2026-12-29) · Notes: [T-12 implementation](../05-implementation/T-12-register-asset.md) · Tests: TC-44 to TC-49
Features: F-04
Decisions: D-005, D-010, D-012, D-034
Size: L · Week 4 · Depends on: T-11, T-09

## What
- Build `/assets/new` from `asset-register.html`:
  - the fields with validation (BR-12);
  - picking the location by click, tap, or centre crosshair + button (D-005 Q2);
  - the live `POST /api/assets/check-location` call, with the outside-Kingdom alert;
  - photo upload checked by file signature and size, then re-encoded (D-012).
- On save, the server re-checks everything. The database assigns the number and the date.

## Recommended approach and why
- **Approach: check twice.** The live check gives instant feedback. The server check on save is the one that counts.
- **Why it suits the business.**
  - Registering assets is the core of the register, and is mostly done from phones (Q-04).
  - Instant feedback avoids a wasted form submit on a slow mobile connection.
  - The server check guarantees no outside-Kingdom location is ever saved (BR-3), even if the page's script is bypassed.
- **Rejected alternative.** A client-side check only. Fast, but anyone can bypass it, and it breaks "data quality".

## Done when
- [ ] All F-04 acceptance criteria pass, including the language and AX criteria (keyboard-only registration including location and photo). **Open:** AC-15, the nearby warning, comes with T-13. In AC-14, the dashboard counts come with T-16. AC-17 and AC-23 need a person with a real phone and real zoom (T-18). The other 19 criteria pass.
- [x] Tests:
  - outside-Kingdom refused by the server even when the live check is skipped;
  - wrong file type or size over 5 MB refused with a bilingual message;
  - asset number unique and assigned by the database.
- [ ] A full registration works on a phone browser. **Open:** it works at phone size with emulated touch (TC-49); a real phone is T-18.
