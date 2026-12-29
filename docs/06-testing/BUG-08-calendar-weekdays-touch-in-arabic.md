# BUG-08 — In the Arabic calendar the names of Thursday and Friday touch
Status: Fixed (2026-12-29)
Task: T-10 · Test case: TC-67 (step 3) · Decision: —
Severity: Minor
Found: 2026-12-29, in the screenshot of the date filter (T-17)

## Steps to reproduce
1. In Arabic at 1280 × 800, open the asset list, then "تصفية", then the calendar of "من".

## Expected / Actual
- **Expected:** seven separate names of days, as in English.
- **Actual:** the full Arabic names are wider than their columns, so "الخميس" and "الجمعة" touch and read as one word. The days are still under the right columns, and the dates are right.

## Fix
`wwwroot/css/assets.css`: in Arabic the names of the days have the next smaller NDS text size and use the whole width of their column.

## Verification
2026-12-29: TC-67 step 3 passes. The smallest gap between two names is now about 7 pixels (Thursday and Friday). There is no automated test: only a browser can measure it.
