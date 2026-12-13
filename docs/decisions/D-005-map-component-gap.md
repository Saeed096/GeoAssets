# D-005 — Interactive map: prototype placeholder and required map behaviour
Status: Accepted (the user chose option A for all four questions, 2026-12-13)
Date: 2026-12-13
Related: F-04, F-05, F-07, F-08, F-09, F-12; D-001 (tech stack, open); D-003 (UI prototype tooling); D-004 (DGA identity)

## Context
GeoAssets needs an interactive map. It shows every active asset (F-08), applies the same search and filters as the list (F-09, BR-11), and lets an administrator pick one location point inside the Kingdom (F-04, F-05, BR-3). The nearby warning (F-07) depends on that point.

The DGA design system copy in `design-system/` (NDS-vanilla `779e1b2`) has **no map component**. The closest NDS pieces are:
- `components/image.md` (`image-photo`, `image-figure`): a static picture, with no movement, markers or point picking;
- `ui-shell/sideinfo.md` and `components/drawer.md`: panels beside or over content, not a map;
- `components/empty.md`: a labelled empty area, useful only as a placeholder.

None of them can show markers, move or zoom, or pick a point.

The map library and the tile provider are part of the tech stack, which is decided in **D-001** (still open). D-003 allows a prototype to load only `nds.css` and `lang-toggle.js`. This record therefore decides two things:
1. how the prototypes show the map now;
2. the map behaviour every screen relies on. Any library chosen in D-001 must deliver it.

It does not choose a library or a provider.

The user decided four questions. Option A was chosen in each one.

## Options considered

### Q1 — How the map appears in the prototypes
#### Option A — Labelled placeholder region, surrounded by real NDS components
- Pros:
  - Every visible control has DGA backing. These are the zoom and locate buttons (`btn-icon`), the status legend (tags), the linked list (`tbl-records`) and the outside-the-Kingdom alert (`alert-inline`).
  - The gap stays visible through a `<!-- MISSING COMPONENT: see D-005 -->` comment.
  - Respects D-003 and D-004, and leaves D-001 open.
- Cons:
  - Looks less realistic to the client than a drawn map.
#### Option B — Static picture of the Kingdom with markers drawn by us
- Pros: looks closer to the final product.
- Cons:
  - The markers and colours would be our own invention, without DGA backing.
  - It breaks the no-hard-coded-colour rule.
  - The picture needs a source and a licence.
#### Option C — Embed a real map library in the prototype now
- Pros: shows real movement and zoom.
- Cons:
  - Pre-empts D-001.
  - Breaks D-003, which allows only NDS CSS and the language script, and the UI check fails.
#### Option D — Do nothing: no map screens until D-001
- Pros: no rework later.
- Cons: blocks the design of F-04, F-05, F-07 and F-08, the core screens.

### Q2 — Picking the location with the keyboard (F-04, F-05, AX-4; Q-34: no typed coordinates, no GPS)
#### Option A — Fixed centre crosshair, then a "Place location at map centre" button
- Behaviour:
  - The user moves the map with the arrow keys, zooms with + / −, and presses the button.
  - With a mouse or a finger, a click or tap on the map places the point directly.
  - The point can be moved the same way before saving.
- Pros:
  - One method works on a computer, a phone and the keyboard.
  - Arrow-key panning is common in map libraries.
  - The button is a plain NDS `btn-standard`.
- Cons: the user has to centre the map first, which is one extra step.
#### Option B — Arrow keys move the point itself over a fixed map
- Pros: precise.
- Cons:
  - Long distances need very many key presses.
  - The behaviour has to be built from scratch in any library.
#### Option C — Search for a place by name, then fine-tune
- Pros: fastest for the user.
- Cons: adds a place-search (geocoding) service that is not in scope. It is recorded as a future proposal (FP-22), not built.

### Q3 — Showing 10,000 assets (F-08)
#### Option A — Cluster close points into a circle with a written count
- Behaviour:
  - A cluster shows text such as «٢٥ أصلاً» / "25 assets".
  - Activating a cluster zooms in.
  - Single markers appear when the map is zoomed in far enough.
- Pros:
  - Readable at Kingdom level and light enough for the 3-second target (F-14).
  - The count is text (AX-3).
- Cons: individual assets in a cluster need a zoom-in, or the linked list.
#### Option B — Always draw every point
- Pros: nothing is hidden.
- Cons:
  - One unreadable blot at Kingdom level.
  - Likely to miss the 3-second target.
#### Option C — Empty map until the user searches or filters
- Pros: very light.
- Cons: contradicts F-08 ("every active asset is shown").

### Q4 — Status markers and keyboard access to assets (AX-3, AX-4)
This follows from the earlier screen choice 3-A: status tags use colour, an icon and text.
#### Option A — Markers reuse the three status-tag icons; the linked list is the keyboard path
- The marker icons:
  - بحالة جيدة / Good: `nds-hgi-checkmark-circle-02`
  - يحتاج إلى صيانة / Needs maintenance: `nds-hgi-alert-circle`
  - خارج الخدمة / Out of service: `nds-hgi-cancel-circle`
- Each marker also has the tag's colour. The legend under the map is the tag group itself.
- Every asset in the current result is reached and opened with the keyboard through the linked list (F-08 AX-4). Tabbing through 10,000 markers is not required.
- Pros:
  - One visual language for tags, markers and the legend.
  - Shape, not only colour, tells the statuses apart.
  - The keyboard path stays usable at any size.
- Cons: a keyboard user picks an asset from the list, not from the marker itself.
#### Option B — Same coloured dot for every status, with the tooltip text
- Pros: simpler markers.
- Cons: fails AX-3 on the map, because the statuses differ only by colour.

## Decision
Option A for all four:
- Q1: a labelled placeholder region surrounded by NDS components.
- Q2: picking by centre crosshair plus button, or by click or tap.
- Q3: clustering with written counts.
- Q4: markers that reuse the status-tag icons, with the linked list as the keyboard path.

## Rationale
- **Q1-A** is the only option that respects D-003 (no extra scripts or styles) and D-004 (no invented visuals), while still designing the core map screens now. B invents unbacked visuals, C pre-empts D-001, and D blocks F-04, F-05, F-07 and F-08.
- **Q2-A** meets AX-4 and Q-34 with one method for keyboard, mouse and touch. It uses only standard map behaviour, so it does not narrow the D-001 choice. B costs too many key presses, and C adds scope.
- **Q3-A** keeps 10,000 assets readable and within the F-14 targets, and it does not hide assets, so F-08 is still met.
- **Q4-A** meets AX-3 on the map (shape plus colour plus legend text) and AX-4 at scale. It also matches the tag style already chosen for lists and details.

## Consequences
- **Prototypes.** Every map area is built the same way:
  - a `role="region"` element with an Arabic and English `aria-label`;
  - a short text saying that the interactive map is decided in D-001;
  - the `<!-- MISSING COMPONENT: see D-005 -->` comment.

  Around it sit the NDS controls: zoom in and out, locate, place point at centre, the legend, and the linked list or the outside-the-Kingdom alert.
- **Requirements carried into D-001.** The chosen library and provider must offer:
  - keyboard pan and zoom, and focusable controls with visible focus;
  - controls and labels that mirror for RTL and LTR, with Arabic and English text;
  - custom marker icons, as listed in Q4;
  - clustering of at least 10,000 points with a count label;
  - a click or tap to place a point, and a centre-crosshair placement;
  - a point-in-Kingdom check, using boundary data;
  - a provider whose licence and data hosting suit a Saudi government entity.
- **Kept possible.** FP-13 (use the phone's position), FP-20 (typed coordinates), FP-22 (place search) and FP-10 (administrative areas) can be added to the same map area later.
- **Follow-up.**
  - D-001 must check the libraries against the list above.
  - Phase 04 needs a task to replace the placeholder with the real map.
  - Phase 06 needs tests for keyboard pan and zoom, point placement and marker shapes (AX-3, AX-4).
