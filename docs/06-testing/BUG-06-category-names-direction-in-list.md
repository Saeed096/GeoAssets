# BUG-06 — A mixed Arabic category name is in the wrong order in the English category list
Status: Open
Task: T-09 · Test case: TC-70 (step 3) · Decision: —
Severity: Minor
Found: 2026-12-29, in the screenshot of the category list (T-17)

## Steps to reproduce
1. Add a category with the Arabic name `كاميرات CCTV en`.
2. Open `/categories` in English.

## Expected / Actual
- **Expected:** the Arabic name reads from right to left, starting with "كاميرات" at the right.
- **Actual:** it is laid out left to right, with "كاميرات" at the left. In the Arabic list it is correct. Names in one language only, like the eight categories of the synthetic data, are not affected.

## Proposed fix
Not done here (T-17 only records). `Features/Categories/_List.cshtml`: the cells have `lang` but no `dir`. Put the name in `<bdi dir="rtl">` (Arabic column) and `<bdi dir="ltr">` (English column), so the alignment of the column does not change.

## Verification
TC-70 step 3 again after the fix.
