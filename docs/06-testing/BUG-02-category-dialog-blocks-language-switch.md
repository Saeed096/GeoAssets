# BUG-02 — The category form covers the language switch, and a click there loses the typed names
Status: Open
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

## Proposed fix
Not done here (T-17 only records).
- Add the language switch inside the dialog of the two category forms: a button with `form="language-form"`, as `_LanguageSwitch.cshtml` has. `language-switch.js` already saves the form values, because the form has an id, and the address stays the same.
- Files: `Features/Categories/_FormDialog.cshtml`, perhaps `Shared/Layout/_LanguageSwitch.cshtml`. A new element in an approved screen needs the user's approval.
- Alternative: show the form as a normal page, like the user form. It is a bigger change to an approved prototype.

## Verification
TC-68 step 4 again after the fix.
