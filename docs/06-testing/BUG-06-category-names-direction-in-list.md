# BUG-06 — A mixed Arabic category name is in the wrong order in the English category list
Status: Fixed (2026-12-29)
Task: T-09 · Test case: TC-70 (step 3) · Decision: —
Severity: Minor
Found: 2026-12-29, in the screenshot of the category list (T-17)

## Steps to reproduce
1. Add a category with the Arabic name `كاميرات CCTV en`.
2. Open `/categories` in English.

## Expected / Actual
- **Expected:** the Arabic name reads from right to left, starting with "كاميرات" at the right.
- **Actual:** it is laid out left to right, with "كاميرات" at the left. In the Arabic list it is correct. Names in one language only, like the eight categories of the synthetic data, are not affected.

## Fix
`Features/Categories/_List.cshtml`: the names are in `<bdi dir="rtl">` and `<bdi dir="ltr">`. The alignment of the columns did not change.

## Verification
2026-12-29: TC-70 step 3 passes in both languages. Automated: `BilingualScreensTests`.
