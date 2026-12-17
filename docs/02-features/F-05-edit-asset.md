# F-05 — Edit an asset and update its status / تعديل أصل وتحديث حالته
Status: Agreed
Source: Business goal — keep asset data, location and current condition reliable ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§6 processes 2–3](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-1, BR-2, BR-3, BR-6, BR-9, BR-12, BR-13](../01-business-analysis/analysis.md#7-business-rules) (nearby re-check BR-4 is in F-07)
Questions: Q-06, Q-11, Q-19, Q-27, Q-29, Q-30, Q-34 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator only

## Description
An administrator edits any field of an active asset except its number and registration date, including changing its status when its condition changes, replacing or removing its photo, and moving its location. Only the current values are kept.

## Acceptance criteria
### Functions
- [ ] **AC-01** An administrator can open an active asset for editing from the list, the map or the asset details.
- [ ] **AC-02** Name, category, status, location, notes and photo can be changed. The same validation as F-04 applies (BR-3, BR-9, BR-12).
- [ ] **AC-03** The asset number and the registration date are shown but cannot be changed (BR-2, BR-13).
- [ ] **AC-04** The status can be changed among the three fixed statuses. Setting "Out of service" keeps the asset active, counted and shown (BR-6).
- [ ] **AC-05** A new photo replaces the old one; the old photo is not kept. The photo can also be removed.
- [ ] **AC-06** A new location outside the Kingdom blocks saving with a clear message (BR-3).
- [ ] **AC-07** When the location or category changes, the nearby check runs again, excluding the asset itself (F-07).
- [ ] **AC-08** After save, the list, map, details and dashboard show the new values.
- [ ] **AC-09** Only the current values are kept; there is no status history (Q-06).
- [ ] **AC-10** Viewers cannot edit (BR-1).

### Language (BR-21, BR-22)
- [ ] **AC-11** All labels, status names and messages appear in the current interface language, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-12** AX-4, AX-5: every edit, including moving the location point and changing the photo, works with the keyboard only, with visible focus.
- [ ] **AC-13** AX-6: fields keep visible labels, and errors are clear and next to the field.
- [ ] **AC-14** AX-3: the status is shown and chosen by its text label, not colour alone.
- [ ] **AC-15** AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Status history and last-inspection date (FP-03). Photo history (FP-19). "Edited by" display (FP-05).

## History
- 2026-12-17 — Criterion IDs F-05.AC-01 to F-05.AC-15 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
