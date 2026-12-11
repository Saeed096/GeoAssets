# F-04 — Register an asset / تسجيل أصل جديد
Status: Agreed
Source: Business goal — one unified, reliable register of asset data, location and condition ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§5 Asset](../01-business-analysis/analysis.md#5-core-entities-and-lifecycle), [§6 process 1](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-1, BR-2, BR-3, BR-9, BR-12, BR-13](../01-business-analysis/analysis.md#7-business-rules) (nearby check BR-4 is in F-07)
Questions: Q-04, Q-11, Q-12, Q-15, Q-19, Q-22, Q-27, Q-29, Q-30, Q-34 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator only

## Description
An administrator registers a field asset from a computer or a phone, without needing to be at the asset. They enter the name, category and status, optionally notes and one photo, and pick the location as one point on the map. The system assigns the asset number and the registration date.

## Acceptance criteria
### Data and validation
- [ ] Mandatory fields: name, category, status, location. Saving is blocked while any is missing, and each missing field is named (BR-12).
- [ ] Name: one field, Arabic or English text, at most 100 characters. A name that already exists is accepted (BR-12).
- [ ] Category: one value chosen from the category list (F-03).
- [ ] Status: one of the three fixed statuses — بحالة جيدة / Good, يحتاج إلى صيانة / Needs maintenance, خارج الخدمة / Out of service.
- [ ] Notes: optional, one field, Arabic or English text, at most 1,000 characters (BR-12).
- [ ] Photo: optional, at most one, JPG or PNG, at most 5 MB. Any other type or size is refused with a message that states the allowed types and size (BR-9).
- [ ] Text in names and notes is stored and shown exactly as entered, in either language (Q-22).

### Location (BR-3)
- [ ] The administrator picks exactly one point on the map. The chosen point is clearly marked and can be moved before saving.
- [ ] A point outside the Kingdom of Saudi Arabia blocks saving, with a clear message saying the location must be inside the Kingdom.
- [ ] Points anywhere inside the Kingdom are accepted.
- [ ] Coordinates are not typed (Q-34); the device's GPS position is not required (Q-19, Q-34).

### System values
- [ ] On save, the system assigns an asset number that is unique across all assets, including deleted ones. It is shown after save and cannot be entered or edited (BR-2).
- [ ] On save, the system sets the registration date in Saudi Arabia time. It is shown as Gregorian DD/MM/YYYY and cannot be edited (BR-13).
- [ ] After save, the new asset appears in the list, on the map and in the dashboard counts (F-08, F-09, F-10).
- [ ] Before saving, the nearby-asset warning runs (F-07).

### Access and devices
- [ ] Viewers cannot reach the registration form or save an asset (BR-1).
- [ ] The whole registration, including picking the location and attaching a photo, can be completed in a phone browser and in a computer browser.

### Language (BR-21, BR-22)
- [ ] All labels, status names, category names, hints and messages appear in the current interface language, with right-to-left / left-to-right layout. The map and form stay usable in both directions.

### Accessibility
- [ ] AX-4: the whole form, including picking and moving the location point on the map and attaching a photo, can be completed with the keyboard only.
- [ ] AX-5: the focused field, button or map control is clearly visible.
- [ ] AX-6: every field has a visible label and shows whether it is mandatory. Error messages name the field and say how to fix it.
- [ ] AX-3: statuses in the form are chosen by their text label, not by colour alone.
- [ ] AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Phone GPS position and direct camera capture (FP-13). Typing coordinates (FP-20). Linear and area assets (FP-08). Bulk import (FP-07). Installation date, value, expected life (FP-04).
