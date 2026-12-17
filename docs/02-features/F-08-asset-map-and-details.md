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
- [ ] **AC-01** The map covers the whole Kingdom and can be moved and zoomed.
- [ ] **AC-02** Every active asset is shown at its saved location. Deleted assets are never shown (BR-5). "Out of service" assets are shown (BR-6).
- [ ] **AC-03** Each of the three statuses has its own marker that differs by shape or symbol as well as colour (AX-3). A legend explains the markers.
- [ ] **AC-04** With search or filters applied, the map shows exactly the assets in the list result (BR-11, F-09).
- [ ] **AC-05** With 10,000 active assets, the map stays readable and usable (for example by grouping close points); the performance targets are checked in F-14.

### Asset details
- [ ] **AC-06** Selecting an asset on the map or in the list shows its details: number, name, category, status, location, photo (if any), notes (if any), registration date as DD/MM/YYYY (BR-13).
- [ ] **AC-07** From the details, the asset's place on the map can be shown, and the user can return to the list.
- [ ] **AC-08** Administrators see edit and delete actions in the details; viewers do not (BR-1).

### Language (BR-21, BR-22)
- [ ] **AC-09** Map controls, legend, status names, category names and detail labels appear in the current interface language, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-10** AX-3: status is never shown by colour alone — on markers, in the legend and in details.
- [ ] **AC-11** AX-4: the map can be moved and zoomed with the keyboard, and every asset in the current result can be reached and opened with the keyboard (for example through the linked list).
- [ ] **AC-12** AX-5: the focused asset or control is clearly visible.
- [ ] **AC-13** AX-6: map controls and the legend have clear names.
- [ ] **AC-14** AX-1, AX-2, AX-7: readable text, adequate contrast between markers and the map background, usable when zoomed to 200 %.

## Out of scope
Existing GIS layers or integration with other bodies (Q-18). Administrative-area boundaries (FP-10). Restricting viewers by area or category (FP-17).

## History
- 2026-12-17 — Criterion IDs F-08.AC-01 to F-08.AC-14 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
