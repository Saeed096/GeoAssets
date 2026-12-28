# D-028 — Arabic text on the map: MapLibre's own support, no plugin
Status: Accepted (approved by the user, 2026-12-28)
Date: 2026-12-28
Related: D-011 (replaces its "RTL text plugin" point only), D-001 open point 3; F-08, F-11; T-05, T-11

## Context
D-011 says Arabic labels need the RTL text plugin. That was true for earlier versions. In MapLibre 6.23.1 the plugin function is marked deprecated: MapLibre "shapes Arabic and reorders bidirectional text itself", and a later release will remove the plugin function ([API page](https://maplibre.org/maplibre-gl-js/docs/API/functions/setRTLTextPlugin/), checked 2026-12-28; the same text is in the package).

## Options considered
### Option A — Use MapLibre's own Arabic support
- Pros: nothing extra to load, host or update. T-05 found the labels correct from country level to street level.
- Cons: newer code than the plugin, so a rare word could still be drawn wrongly.
### Option B — Load the RTL plugin as D-011 says
- Pros: used for years in earlier versions.
- Cons: deprecated, one more file on every map, and it will stop working in a later release. It was not tried with version 6 in T-05.
### Option C — Move to a paid MapTiler basemap
- Pros: supported by a company.
- Cons: a cost and an outside service. The labels would still be drawn by MapLibre, so it solves nothing here.

## Decision
Option A.

## Rationale
The labels are already correct without the plugin, and the library's makers advise against it.

## Consequences
- D-001 open point 3 (Arabic labels) is closed. The rest of D-011 stays in force.
- T-11 loads no plugin. T-17 looks at the map labels again.
- **Revisit if** a wrong Arabic label is found. The plugin function still exists in 6.23.1.
