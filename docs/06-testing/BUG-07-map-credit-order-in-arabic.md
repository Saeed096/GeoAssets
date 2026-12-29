# BUG-07 — In Arabic the map credit shows the © sign after the name
Status: Open
Task: T-11 · Test case: TC-67 (step 3) · Decision: D-011
Severity: Minor
Found: 2026-12-29, in the screenshots of every map (T-17)

## Steps to reproduce
1. In Arabic, open the asset list, the details or the asset form, and look at the corner of the map.

## Expected / Actual
- **Expected:** "© OpenStreetMap", as in English.
- **Actual:** "OpenStreetMap ©". The text is laid out right to left, so the sign moves to the other side.

## Proposed fix
Not done here (T-17 only records). `wwwroot/js/map.js`: add `dir="ltr"` to the link in `attribution`.

## Verification
TC-67 step 3 again after the fix.
