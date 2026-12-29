# T-17 — Bilingual completeness check on every screen
Status: Done (2026-12-29) · Notes: [T-17 notes](../05-implementation/T-17-bilingual-check.md) · Tests: TC-67 to TC-70 · Bugs found and fixed: BUG-02 to BUG-08
Features: F-11
Decisions: D-014
Size: S · Week 6 · Depends on: T-07..T-16

## What
Check every screen, message, alert, validation error and confirmation in Arabic and English:
- direction (RTL / LTR), menus, tables, dialogs and map controls;
- mixed Arabic and English names and notes;
- switching the language in the middle of a form and on a filtered list.

Record the results per screen for phase 06.

## Recommended approach and why
- **Approach.** The automated missing-key check (T-03) plus a scripted walk-through of every screen in both languages, with screenshots.
- **Why it suits the business.**
  - The client asked that both languages cover every element, message and alert (BR-22).
  - Error messages and edge states are exactly what a normal demo never shows. A scripted walk-through reaches them.
- **Rejected alternative.** A spot check of the main pages. It is quicker, but misses error messages, which are where untranslated text usually hides.

## Done when
- [x] Every screen has been checked in both languages, and the result is recorded.
- [x] No untranslated text is found, or each finding is raised as BUG-xx.
