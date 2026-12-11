# F-08 — Asset map and asset details / خريطة الأصول وعرض التفاصيل
Status: Agreed
Source: Business goal — know where assets are and what state they are in; accurate display of locations ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§3](../01-business-analysis/analysis.md#3-scope), [§6 process 8](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-1, BR-5, BR-6, BR-11, BR-13](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-12, Q-15, Q-17, Q-18, Q-21, Q-27 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator, Viewer

## Description
All users see every active asset as a point on an interactive map covering the whole Kingdom. Statuses are told apart on the map. Selecting an asset, on the map or in the list, shows its details. The map shows the same result set as the list when search or filters are applied (F-09).

## Acceptance criteria
### Map
- [ ] The map covers the whole Kingdom and can be moved and zoomed.
- [ ] Every active asset is shown at its saved location. Deleted assets are never shown (BR-5). "Out of service" assets are shown (BR-6).
- [ ] Each of the three statuses has its own marker that differs by shape or symbol as well as colour (AX-3). A legend explains the markers.
- [ ] With search or filters applied, the map shows exactly the assets in the list result (BR-11, F-09).
- [ ] With 10,000 active assets, the map stays readable and usable (for example by grouping close points); the performance targets are checked in F-14.

### Asset details
- [ ] Selecting an asset on the map or in the list shows its details: number, name, category, status, location, photo (if any), notes (if any), registration date as DD/MM/YYYY (BR-13).
- [ ] From the details, the asset's place on the map can be shown, and the user can return to the list.
- [ ] Administrators see edit and delete actions in the details; viewers do not (BR-1).

### Language (BR-21, BR-22)
- [ ] Map controls, legend, status names, category names and detail labels appear in the current interface language, with right-to-left / left-to-right layout.

### Accessibility
- [ ] AX-3: status is never shown by colour alone — on markers, in the legend and in details.
- [ ] AX-4: the map can be moved and zoomed with the keyboard, and every asset in the current result can be reached and opened with the keyboard (for example through the linked list).
- [ ] AX-5: the focused asset or control is clearly visible.
- [ ] AX-6: map controls and the legend have clear names.
- [ ] AX-1, AX-2, AX-7: readable text, adequate contrast between markers and the map background, usable when zoomed to 200 %.

## Out of scope
Existing GIS layers or integration with other bodies (Q-18). Administrative-area boundaries (FP-10). Restricting viewers by area or category (FP-17).
