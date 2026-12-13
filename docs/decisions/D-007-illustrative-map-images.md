# D-007 — Illustrative map images inside the map placeholders
Status: Accepted
Date: 2026-12-13
Related: D-005 (builds on its Q1), D-003, D-001, F-04, F-05, F-07, F-08, F-09, F-12

## Context
D-005 (Accepted) decided that the UI prototypes show the map as a labelled placeholder with real NDS controls around it, because NDS has no map component and the map library is chosen later in D-001. For the client presentation, an empty placeholder does not show what the map will look like: markers, status colours, groups of close assets, the centre crosshair. The user asked for a way to show a map in the prototypes. D-005 is accepted and is not edited; this record adds to it.

## Options considered
### Option A — Illustrative SVG map images drawn for the prototype
- A drawn street map (not a real place), with asset markers that reuse the three status colours and icons, group circles with their count, and the centre crosshair. One image per map state: asset map, location picker, single asset, no result.
- Pros: shows the client the intended look. No licence, no download and no map library, so D-001 stays open and D-003 (static pages, no scripts) holds. The images live in `docs/03-design/ui/assets/` like the sample photo.
- Cons: static: no pan or zoom, and the streets are not real.

### Option B — A real OpenStreetMap snapshot of Riyadh with markers drawn on it
- Pros: looks real.
- Cons: needs a download and the "© OpenStreetMap contributors" credit on the image. Markers must be baked into the image, because the prototypes do not allow `style` positioning.

### Option C — A real interactive map library
- Pros: the best demonstration.
- Cons: breaks D-003 (no scripts besides the language toggle) and chooses a map library before D-001.

### Option D — Keep the empty placeholder (do nothing)
- Pros: no work.
- Cons: the client cannot see the map design.

## Decision
Option A: illustrative SVG map images inside the D-005 placeholders. Chosen by the user on 2026-12-13.

## Rationale
It is the only option that shows the client the map design without a licence, a download, a script or an early choice of map library. Options B and C each break a rule or pre-empt D-001, and D does not meet the need.

## Consequences
- Each map card keeps the `<!-- MISSING COMPONENT: see D-005 -->` comment and its NDS controls. The empty placeholder is replaced by `<figure class="nds-image">` with the image, a full text alternative (AX-1) and a caption "صورة توضيحية، وليست خريطة حقيقية" / "Illustration, not a real map".
- The images are illustrations, like the sample photo: the "tokens only" rule applies to page markup, not to image files. Their colours are copied from the NDS palette at 779e1b2 (`--colors-green-600`, `--colors-yellow-500`, `--colors-red-600`, `--colors-primary-600`, `--colors-neutral-*`), so they match the status tags. If the palette changes, redraw them.
- The status meaning on the map is carried by icon shape as well as colour (tick, exclamation, cross), as D-005 Q4 requires.
- They are not a design for the real map library. D-001 and the implementation still have to meet every D-005 requirement (keyboard path through the list, clustering, Arabic labels).
