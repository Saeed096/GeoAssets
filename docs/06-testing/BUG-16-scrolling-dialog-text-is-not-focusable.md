# BUG-16 — On a low screen the scrolling text of three dialogs has no focus stop of its own
Status: Fixed
Task: T-13 (also T-15 and T-07) · Test case: TC-74 (step 2) · Criteria: F-12.AC-06 (AX-4), F-12.AC-09 (AX-7)
Severity: Minor (axe-core: serious, `scrollable-region-focusable`, WCAG 2.1.1)
Found: 2026-12-29, cf2df09, axe-core 4.14.1

## Steps to reproduce
1. Use a window of 640 × 400 (200 % zoom) or 812 × 375 (a phone in landscape).
2. Open the nearby warning. Its text and list scroll, about 190 to 230 px. At 812 × 375 in English the same happens in the delete dialog of an asset with a long name (18 px) and in the session warning (32 px).
3. Run axe-core, or look for a `tabindex` on `.nds-card-content`.

## Expected / Actual
- **Expected:** the scrolling part can be reached with Tab in every browser.
- **Actual:** it has no `tabindex`. Edge and Chrome make such a part reachable by themselves: Tab reaches it, a ring shows, and the arrows scroll it (checked). A browser that does not do this leaves a keyboard user without a way to read the rest of the list. Safari and Firefox were not tested.

## Proposed fix
Give the scrolling `.nds-card-content` of these dialogs `tabindex="0"`, `role="group"` and `aria-labelledby` with the title of the dialog, only while it scrolls. NDS already does this for wide tables. The session warning is built by NDS itself, so it needs a line in `session-timeout.js`, or stays as it is.

## Fix
`wwwroot/js/keyboard.js`, for all dialogs of signed-in pages: while the text of an open dialog scrolls, it is a Tab stop and a group with the name of the dialog. It is checked again when the window changes its size. The session warning is covered too.

## Verification
2026-12-29, in Edge, Arabic and English: Tab reaches the text of the nearby warning at 640 × 400, with a ring. At 1280 × 800, where all fits, there is no extra stop. Safari and Firefox were not tested.
