# D-030 — Place names outside the Kingdom on the basemap
Status: Accepted (approved by the user, 2026-12-28)
Date: 2026-12-28
Related: D-011, D-018, Q-39; F-08, F-11; T-05, T-11, T-21

## Context
The basemap shows the names in OpenStreetMap. T-05 found names that a Saudi government client may not accept:
- «إسرائيل» / "Israel" is shown at the opening view, next to «الأراضي الفلسطينية»;
- the English map says "Persian Gulf". The Arabic map says «الخليج العربي».

Q-39 set no rule about borders on the map, and nobody has asked the client about names.

## Options considered
### Option A — Keep the names as they are
- Pros: no work.
- Cons: the client sees these names on the first screen of the demo.
### Option B — Show place names inside the Kingdom only, and write "Arabian Gulf" in English
- Pros: removes the whole question. The map is about assets inside the Kingdom, so nothing useful is lost. Borders and coasts stay.
- Cons: a small style change in T-11. Neighbouring countries appear without names.
### Option C — Keep all names and correct them one by one from an official Saudi list
- Pros: a complete map with the official names.
- Cons: needs the list and the client's review, and must be repeated for each new basemap.
### Option D — Another basemap provider
- Pros: none certain; its names would need the same review.
- Cons: cost and an outside service.

## Decision
Option B.

## Rationale
It is the smallest change that keeps a naming question out of the demo, and users lose nothing they need. If the client wants the neighbours named, Option C can follow with their list.

## Consequences
- T-11 changes the label layers of the map style.
- T-21 tells the client about this choice in the demo notes.
- Until T-11, the test page of T-05 still shows all names.
