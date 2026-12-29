# BUG-12 — The borders of the form fields have a contrast of 2.5:1
Status: Closed, not fixed: accepted by the user, 2026-12-29 ([D-038](../decisions/D-038-field-borders-keep-the-nds-colour.md))
Task: T-02 · Test case: TC-71 (step 3) · Criteria: F-12.AC-04 (AX-2)
Severity: Minor
Found: 2026-12-29, cf2df09, computed from the colours on the page

## Steps to reproduce
1. Open any form: sign-in, the search of `/assets`, register, edit, categories, users.
2. Compare the border of an empty field with the white behind it.

## Expected / Actual
- **Expected:** at least 3:1, the usual limit for the parts that show where a control is (WCAG 1.4.11).
- **Actual:** the border is `rgb(157, 164, 174)` on white, which is **2.51:1**. It is the NDS token `--form-field-border-default`, so it is the same on every form. The border is the only thing that marks an empty field.

All texts pass (at least 4.5:1). A field with focus gets a thick dark line, and a field with an error gets a red border and a message.

The number and the date on the edit page have an even lighter border (1.46:1). They cannot be changed, so this limit does not apply to them.

## Proposed fix
Set `--form-field-border-default` to a darker NDS neutral with at least 3:1, in one line of the application's own CSS. This departs from "NDS as is" (D-003, D-009) and changes the look of every form, so it needs the user's approval and a D-xxx. The alternative is to accept the NDS colour as it is and record that.
