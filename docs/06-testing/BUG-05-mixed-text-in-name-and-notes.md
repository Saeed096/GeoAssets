# BUG-05 — Mixed Arabic and English notes and names are scrambled in the asset form and the notes
Status: Fixed (2026-12-29)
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

## Fix
`wwwroot/css/assets.css`: `unicode-bidi: plaintext` for the name and notes fields and for the notes in the details. Each line gets the direction of its own language. `dir="auto"` was not used, because an empty field would then start at the left in Arabic too.

## Verification
2026-12-29: TC-70 steps 1 and 2 pass in both languages, in the form and in the details. An empty field still starts on the side of the page's language. There is no automated test: only a browser can show the order of the text.
