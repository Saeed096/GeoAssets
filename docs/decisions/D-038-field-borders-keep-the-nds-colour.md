# D-038 — The borders of form fields keep the NDS colour
Status: Accepted (the user chose option B, 2026-12-29)
Date: 2026-12-29
Related: D-003, D-004, D-009; F-12.AC-04 (AX-2); T-02, T-18; BUG-12; TC-71

## Context
T-18 measured the border of an empty form field: `rgb(157, 164, 174)` on white, a contrast of **2.51:1**. WCAG 1.4.11 asks for 3:1 for the parts that show where a control is. The colour is the NDS token `--form-field-border-default`, so it is the same on every form. AX-2 asks for "adequate colour contrast" for text and important controls, without a number.

## Options considered
### Option A — A darker NDS neutral for the borders, set in the application's own CSS
- Pros: reaches 3:1. The border is the only thing that marks an empty field, so people with weak sight find it more easily.
- Cons: every form looks a little different from NDS and from the approved prototypes. One more exception to keep when NDS is updated.
### Option B — Keep the NDS colour as it is
- Pros: the forms stay exactly as the government design system defines them (D-003, D-009). No code change.
- Cons: the borders stay under 3:1. A formal WCAG audit could report it.

## Decision
Option B. Claude had recommended option A; the user chose to keep the NDS colour.

## Rationale
- The product follows NDS as is, and the colour comes from NDS.
- What limits the effect: every field has a visible label with enough contrast, a field with focus gets a thick dark line, and a field with an error gets a red border and a message.
- A formal WCAG audit is out of scope for the POC (F-12).

## Consequences
- BUG-12 is closed without a fix.
- Step 3 of TC-71 accepts the NDS border colour. All texts must still have at least 4.5:1.
- The known gap is 2.51:1 against 3:1. It should be named if a formal audit is planned for go-live.
- **Revisit if:** NDS changes the colour, users report that they cannot find the fields, or a formal audit is required.
