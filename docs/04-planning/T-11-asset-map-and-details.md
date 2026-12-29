# T-11 — Asset map, details and photos
Status: Done (2026-12-29) · Notes: [T-11 implementation](../05-implementation/T-11-asset-map-and-details.md) · Tests: TC-38 to TC-43
Features: F-08
Decisions: D-005, D-011, D-012
Size: L · Week 4 · Depends on: T-05, T-10

## What
- Turn the T-05 test into the real map module on `/assets`:
  - points from `GET /api/assets/points` with the same filters (BR-11);
  - clusters with counts;
  - status markers and the legend partial;
  - NDS map controls.
- Asset details page `/assets/{number}`, with admin-only edit and delete actions.
- Photo endpoint with a permission check (D-012).
- "Show on map" and "back to list" links.
- Keyboard path to every asset through the linked list (D-005 Q4).

## Recommended approach and why
- **Approach.** The server renders the details page. The map module only draws points and handles clicks; it holds no business logic.
- **Why it suits the business.**
  - F-08 must work for all users, on phones, by keyboard. A server-rendered details page is the most reliable for all three.
  - The map stays a replaceable "view". If the client later wants an official basemap (D-011 revisit), only the module changes.
- **Rejected alternative.** Details in a map popup only. It is compact, but hard to use with the keyboard and on small phones (AX-4, AX-7).

## Done when
- [ ] All F-08 acceptance criteria pass, including the language and AX criteria. **Open:** in AC-08, the administrator's Edit comes with T-14 and Delete with T-15, because their pages do not exist yet. AC-14 needs a person with a real phone and real zoom (T-18). The other 12 criteria pass.
- [x] Deleted assets never appear on the map. With any filter, the map shows exactly the list result (BR-5, BR-11).
- [x] Viewers see no edit or delete actions, and the photo address refuses unsigned users.
