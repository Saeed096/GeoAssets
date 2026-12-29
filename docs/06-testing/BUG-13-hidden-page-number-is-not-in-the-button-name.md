# BUG-13 — A screen reader does not hear which page of the list is open
Status: Fixed
Task: T-10 · Test case: TC-71 (step 4) · Criteria: F-12.AC-08 (partly), F-09.AC-20
Severity: Minor
Found: 2026-12-29, cf2df09. TC-37 left the question open for T-18

## Steps to reproduce
1. Open `/assets?page=5` with the 10,000 synthetic assets.
2. Look at the page links under the table: 1, 2, 3, **5 …**, 400.
3. Read the name of the button "5 …" with a screen reader or in the accessibility tree.

## Expected / Actual
- **Expected:** the name contains the number that is shown, and the button is marked as the open page.
- **Actual:** the button shows "5" but its name is only "More pages" («المزيد من الصفحات»), without `aria-current`. No page link is marked as open. Someone who uses voice control and says "5" does not reach it either.

Pages 1 to 3 and the last page are right. The text above the table still tells the position, so the information is not lost.

## Proposed fix
NDS builds this button (`nds-pagination.js`). The app must not change the NDS files (D-024), so after NDS has built the links, a few lines of our own script on `/assets` can put the number into the button's name and add `aria-current="page"`.

## Fix
`wwwroot/js/page-links.js`, on `/assets` only: the button is named "5 - More pages" and has `aria-current="page"`.

## Verification
2026-12-29, in Edge with the keyboard, in Arabic and English: failed on the build before the fix, passes after it. Pages 1, 5 and 399.
