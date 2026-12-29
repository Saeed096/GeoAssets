# BUG-10 — The photo field has a Tab stop with no visible focus
Status: Fixed
Task: T-12 · Test case: TC-73 (step 2) · Criteria: F-12.AC-07 (AX-5)
Severity: Minor
Found: 2026-12-29, cf2df09, Edge (Chromium)

## Steps to reproduce
1. Sign in as an administrator and open `/assets/new` (or `/assets/{number}/edit`), in Arabic or English, on a computer or at phone size.
2. With the keyboard, move to "Place location at map centre", then press Tab.
3. Press Tab again.

## Expected / Actual
- **Expected:** one stop for the photo, on "Choose photo", with a clear focus ring.
- **Actual:** the first Tab lands on the real file field (`#asset-photo`). It lies over the button with `opacity: 0`, so nothing on the page shows where the focus is. Only the second Tab reaches the button, which has a ring. The screen reader meets the same control twice.

The function itself works: both stops open the file window.

## Proposed fix
- In `Features/Assets/_AssetForm.cshtml`, add `tabindex="-1"` to `#asset-photo`. The button already does the same work.
- The links of the error summary point to `#asset-photo`, so they would still put the focus on the invisible field. Lead the photo's link to the "Choose photo" button instead.
- Check afterwards that the photo is still sent with the form (TC-46, TC-63) and repeat TC-73.

## Fix
`Features/Assets/_AssetForm.cshtml`: the invisible file field is out of the Tab order and hidden from the screen reader. The button carries the hint and the mistake, and the error summary leads to it.

## Verification
2026-12-29, in Edge with the keyboard, in Arabic and English: failed on the build before the fix, passes after it. A photo can still be chosen. Automated: `TC73_The_photo_has_one_keyboard_stop_and_its_mistake_leads_there`.
