# BUG-08 — In the Arabic calendar the names of Thursday and Friday touch
Status: Open
Task: T-10 · Test case: TC-67 (step 3) · Decision: —
Severity: Minor
Found: 2026-12-29, in the screenshot of the date filter (T-17)

## Steps to reproduce
1. In Arabic at 1280 × 800, open the asset list, then "تصفية", then the calendar of "من".

## Expected / Actual
- **Expected:** seven separate names of days, as in English.
- **Actual:** the full Arabic names are wider than their columns, so "الخميس" and "الجمعة" touch and read as one word. The days are still under the right columns, and the dates are right.

## Proposed fix
Not done here (T-17 only records). The calendar is a component of the NDS library, which the project uses as it is. The smallest fix is a rule in `wwwroot/css/assets.css`: a smaller font for the day names, or a wider calendar in Arabic. Check the text size with AX-1.

## Verification
TC-67 step 3 again after the fix.
