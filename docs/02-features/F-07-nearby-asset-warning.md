# F-07 — Nearby-asset warning (10 m) / تنبيه الأصول المتقاربة
Status: Agreed
Source: Business goal — reduce duplicate registration ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§6 processes 1–2](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-4, BR-5](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-13 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator (during register and edit)

## Description
When an administrator saves a new asset, or changes an asset's location or category, the system checks for active assets of the same category within 10 m. If any exist, it warns and lets the administrator decide. It never blocks saving, and no reason is recorded.

## Acceptance criteria
- [ ] On register (F-04), if one or more active assets of the same category lie within 10 m (inclusive) of the chosen point, a warning appears before the asset is saved.
- [ ] On edit (F-05), the check runs only when the location or the category changes, and the asset itself is excluded.
- [ ] Assets of other categories, and deleted assets, never trigger the warning (BR-4, BR-5).
- [ ] An asset at 10 m or less triggers the warning; an asset just beyond 10 m does not (tested with prepared points).
- [ ] The warning lists the nearby assets with number, name, status and distance, so the administrator can check them.
- [ ] The administrator can save anyway or go back and change the asset. Saving anyway is allowed and asks for no reason.
- [ ] The 10 m distance is fixed and cannot be changed in the interface.

### Language (BR-21, BR-22)
- [ ] The warning text, list and buttons exist in Arabic and English, with right-to-left / left-to-right layout. Distances use the metre unit in both languages.

### Accessibility
- [ ] AX-4, AX-5: the warning can be read and answered (save anyway / go back) with the keyboard only; focus moves to the warning and is clearly visible.
- [ ] AX-6: the warning explains in plain words what was found and what each choice does.
- [ ] AX-3: the warning is marked by text and an icon, not colour alone.
- [ ] AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Distance per category (FP-16).
