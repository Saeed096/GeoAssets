# BUG-14 — The user menu stays open when Tab leaves it
Status: Fixed
Task: T-02 · Test case: TC-73 (step 3) · Criteria: F-12.AC-07 (AX-5)
Severity: Minor
Found: 2026-12-29, cf2df09, Edge (Chromium)

## Steps to reproduce
1. On a computer, move to the user button in the header with Tab and press Enter. The menu opens and the page behind it goes dark.
2. Press Tab twice: past "Sign out" and out of the menu.

## Expected / Actual
- **Expected:** the menu closes when the focus leaves it, or the focus stays in the menu until it is closed.
- **Actual:** the menu and the dark layer stay. The focus moves on through the page behind the dark layer, where its ring is hard to see. On a phone the first stop there is the narrow button of the side menu.

Escape closes the menu at any time, so this is not a keyboard trap.

## Proposed fix
The menu is an NDS component. Either close it from our own script when the focus leaves it, or accept the NDS behaviour. The script would go next to `language-switch.js`, for all signed-in pages.

## Fix
`wwwroot/js/user-menu.js`, for all signed-in pages: the user menu closes when the focus leaves it. On a phone the drawer around it closes too, with the dark layer.

## Verification
2026-12-29, in Edge with the keyboard, in Arabic and English: failed on the build before the fix, passes after it. At computer and phone size (emulated).
