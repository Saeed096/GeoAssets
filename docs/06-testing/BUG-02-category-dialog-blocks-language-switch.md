# BUG-02 — The category form covers the language switch, and a click there loses the typed names
Status: Fixed (2026-12-29)
Task: T-09 · Test case: TC-68 (step 4) · Decision: D-014
Severity: Major
Found: 2026-12-29, while switching the language in the middle of each form (T-17)

## Steps to reproduce
1. Sign in as an administrator and open `/categories/new` (or `/categories/{id}/edit`).
2. Type an Arabic and an English name.
3. Click the language switch in the header.

## Expected / Actual
- **Expected (F-11.AC-02):** the switch can be used on every screen, and the typed names stay.
- **Actual:** the form is a modal dialog over the page, so the switch behind it is dimmed and cannot be used. The click counts as a click outside the dialog: the dialog closes, the address becomes `/categories`, the language does not change and both typed names are lost. The same happens in both languages and on both addresses. With the keyboard the switch cannot be reached either, because everything behind a modal dialog is inert.

**Why it matters:** these two forms are the only ones with an address of their own where the switch does not work, and the user loses input without a warning.

## Fix
The dialog of the two category forms has its own language switch, next to the close button. It uses the same hidden form as the switch in the header, so `language-switch.js` keeps the typed names and the address. File: `Features/Categories/_FormDialog.cshtml`, and the prototype `docs/03-design/ui/category-form.html`.

The alternative was a normal page instead of a dialog. It would change an approved screen much more. The user asked for the fix on 2026-12-29.

## Verification
2026-12-29: TC-68 step 4 passes in both languages and both directions, with the mouse and with the keyboard, also after a refused save. The dialog also fits at 375 × 812. Automated: `BilingualScreensTests`.
