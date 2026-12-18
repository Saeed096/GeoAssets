# T-03 — Bilingual infrastructure: language cookie, resources, dates
Status: Done (2026-12-18) · Notes: [T-03 implementation](../05-implementation/T-03-bilingual-infrastructure.md) · Tests: TC-07, TC-08, TC-09, TC-10
Features: F-11
Decisions: D-014, D-009, D-026
Size: M · Week 1 · Depends on: T-02

## What
- Add the language cookie and `POST /language` (D-014):
  - Arabic is the default;
  - `lang` and `dir` are set on `<html>` on the server.
- Add resource files `ar` and `en` for all interface texts. Start from `design-system/assets/i18n/` for the NDS texts.
- Keep unsaved form values across a language switch (session storage).
- Add one shared date formatter: Gregorian DD/MM/YYYY in Saudi time, in both languages (BR-13).
- Add an automated check that fails when a key exists in one language file but not the other (BR-22).

## Recommended approach and why
- **Approach.** Build the bilingual mechanics once, before any feature screen.
- **Rule: no hard-coded text.** Every feature after this one only adds keys.
- **Why it suits the business.**
  - BR-21 and BR-22 apply to every screen, message and alert.
  - Retrofitting translations at the end is where untranslated text slips through. The client explicitly asked for full coverage in both languages (round 3).
- **The missing-key check.** It turns "no untranslated text" into a test that runs on every build, not a manual review.
- **Rejected alternative.** Arabic first, English added at the end. It halves early effort, but guarantees a late, error-prone translation pass.

## Done when
- [x] First visit opens in Arabic. After a switch, the choice survives closing the browser, before and after sign-in (BR-21).
- [x] Switching in the middle of a form keeps the typed values (F-11).
- [x] The missing-key check fails on a deliberately missing key, then passes.
- [x] Dates show as DD/MM/YYYY in both languages.
- [x] AX-4, AX-6: the language switch works by keyboard, and each language is named in its own script.
