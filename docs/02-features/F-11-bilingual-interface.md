# F-11 — Bilingual interface / واجهة ثنائية اللغة
Status: Agreed
Source: Constraint — Arabic and English interface with language switching ([analysis §9](../01-business-analysis/analysis.md#9-constraints), [§3](../01-business-analysis/analysis.md#3-scope)); serves the ease-of-use goal ([§2](../01-business-analysis/analysis.md#2-problem-and-goals))
Priority: Must
Rules: [BR-13, BR-21, BR-22](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-22, Q-29, Q-35 ([question-log](../01-business-analysis/question-log.md))
Roles: All users (and the sign-in screen)

## Description
The whole interface is available in Arabic and English. Arabic is the default on first use. Users can switch at any time, and the choice is remembered on the device. Arabic is shown right-to-left, English left-to-right. Each feature F-01 to F-10 also carries its own language criteria; this feature holds the whole-system rules.

## Acceptance criteria
- [ ] **AC-01** On first use on a device, the interface opens in Arabic (BR-21).
- [ ] **AC-02** A language switch is visible on every screen, including sign-in, and changes the language without losing the user's place or unsaved form input.
- [ ] **AC-03** The chosen language is remembered on that device and used on the next visit, before and after sign-in (BR-21).
- [ ] **AC-04** Arabic screens are laid out right-to-left and English screens left-to-right, including menus, forms, tables, dialogs and map controls (BR-22).
- [ ] **AC-05** Every interface element, message, alert, validation error and confirmation exists in both languages. A check of all screens in both languages finds no untranslated text (BR-22).
- [ ] **AC-06** Asset names and notes are shown as entered, in whichever language they were written; mixed Arabic/English text displays correctly in both interface languages (Q-22).
- [ ] **AC-07** Category names follow the interface language (F-03).
- [ ] **AC-08** Dates are Gregorian DD/MM/YYYY in both languages (BR-13).

### Accessibility
- [ ] **AC-09** AX-4, AX-5: the language switch can be reached and used with the keyboard, with visible focus.
- [ ] **AC-10** AX-6: the switch is labelled clearly (each language named in its own script).
- [ ] **AC-11** AX-1: Arabic and English text both use a readable size and font.

## History
- 2026-12-17 — Criterion IDs F-11.AC-01 to F-11.AC-11 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
