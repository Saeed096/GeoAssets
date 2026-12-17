# F-06 — Delete an asset (soft delete) / حذف أصل (حذف منطقي)
Status: Agreed
Source: Business goal — a reliable register without duplicate or wrong entries ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§5 Lifecycle](../01-business-analysis/analysis.md#5-core-entities-and-lifecycle), [§6 process 4](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-1, BR-2, BR-5, BR-6, BR-8](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-09, Q-33 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator only

## Description
An administrator deletes an asset that should no longer appear. Deletion is logical: the asset is kept on record but hidden everywhere. "Deleted" and "archived" mean the same thing. There is no restore screen.

## Acceptance criteria
- [ ] **AC-01** An administrator can delete an active asset from its details or the list, after confirming in a dialog that names the asset number and name.
- [ ] **AC-02** After deletion, the asset no longer appears in the list, on the map, in search results, in filter results or in the dashboard counts (BR-5).
- [ ] **AC-03** A deleted asset is not considered by the nearby-asset warning (BR-5, F-07).
- [ ] **AC-04** A deleted asset's number is never given to another asset (BR-2).
- [ ] **AC-05** A category used by a deleted asset still cannot be deleted (BR-8, F-03).
- [ ] **AC-06** The interface offers no way to view or restore deleted assets (BR-5).
- [ ] **AC-07** Setting an asset "Out of service" is not deletion: the asset stays visible and counted (BR-6).
- [ ] **AC-08** Viewers cannot delete (BR-1).

### Language (BR-21, BR-22)
- [ ] **AC-09** The delete control, confirmation dialog and messages exist in Arabic and English, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-10** AX-4, AX-5: delete and its confirmation work with the keyboard only; focus moves into the dialog and back afterwards, and is clearly visible.
- [ ] **AC-11** AX-6: the confirmation text says clearly what will happen.
- [ ] **AC-12** AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
View and restore deleted assets (FP-06). "Deleted by" record (FP-05).

## History
- 2026-12-17 — Criterion IDs F-06.AC-01 to F-06.AC-12 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
