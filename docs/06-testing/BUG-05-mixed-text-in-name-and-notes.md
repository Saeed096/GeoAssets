# BUG-05 — Mixed Arabic and English notes and names are scrambled in the asset form and the notes
Status: Open
Task: T-12 · Test case: TC-70 (steps 1–2) · Decision: —
Severity: Major
Found: 2026-12-29, in the screenshots of the asset form and the details (T-17)

## Steps to reproduce
1. Register an asset with these notes, on two lines:
   `الوصول من بوابة Gate 3، ثم الطابق 2.`
   `Call أحمد before the visit (نوبة night).`
2. Open the edit form in English and in Arabic, then the details in both.

## Expected / Actual
- **Expected (F-11.AC-06):** each line reads in the order of its own language, in both interface languages.
- **Actual:**
  - **Form, English:** the Arabic line is laid out left to right, so its parts are in the wrong order and the full stop is at the wrong end. A name that starts in Arabic, such as `مقعد Bench 77 - King Fahd`, has the same problem.
  - **Form, Arabic:** the English line is laid out right to left: "Call" is at the right and the full stop at the left. Names that start in English have the same problem.
  - **Details, both languages:** the first line is correct, but the second takes its direction from the first and is scrambled.

The stored text is correct. The name is shown correctly in the list, the details, the dialogs and the nearby assets.

**Why it matters:** the criterion names mixed text explicitly, and in this market mixed notes are normal.

## Proposed fix
Not done here (T-17 only records). The form is shared by T-12 and T-14; the details are from T-11.
- `Features/Assets/_AssetForm.cshtml`: `dir="auto"` on `#asset-name` and `#asset-notes`. A `<textarea>` with `dir="auto"` sets the direction for each line by itself.
- `wwwroot/css/assets.css`: `unicode-bidi: plaintext` for the notes in the details, so each line gets its own direction.

## Verification
TC-70 steps 1 and 2 again after the fix.
