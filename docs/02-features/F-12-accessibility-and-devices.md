# F-12 — Accessibility on computers and phones / سهولة الوصول على الحاسب والجوال
Status: Agreed
Source: Success criterion "ease of use" ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals)); browser use on computers and phones and basic accessibility ([§8](../01-business-analysis/analysis.md#8-volumes-performance-coverage), [§9](../01-business-analysis/analysis.md#9-constraints))
Priority: Must
Rules: AX-1 to AX-7 ([analysis §8](../01-business-analysis/analysis.md#8-volumes-performance-coverage))
Questions: Q-04, Q-34, Q-36 ([question-log](../01-business-analysis/question-log.md)); browser on computers and phones from the brief
Roles: All users

## Description
Every screen works in a browser on computers and phones, and meets the basic accessibility practices AX-1 to AX-7. Each feature F-01 to F-11 carries its own AX criteria; this feature holds the whole-system check that is run on every screen, in both languages.

## Acceptance criteria
### Devices
- [ ] **AC-01** Every screen and function works in current browsers on a computer and on a phone, in both portrait and landscape on the phone, without horizontal scrolling of the page.
- [ ] **AC-02** An administrator can complete every administrator function from a phone (Q-04).

### Accessibility (checked on every screen, in Arabic and in English)
- [ ] **AC-03** AX-1: text is clear and readable, with a comfortable minimum size on computers and phones.
- [ ] **AC-04** AX-2: text and important controls have adequate colour contrast against their background (checked with a contrast tool).
- [ ] **AC-05** AX-3: asset statuses are never told apart by colour only — markers, list, details, forms and dashboard also use a shape, symbol or text label.
- [ ] **AC-06** AX-4: every function can be done with the keyboard only, including map actions, dialogs and photo upload, with no keyboard trap.
- [ ] **AC-07** AX-5: the element with keyboard focus is always clearly visible.
- [ ] **AC-08** AX-6: every field has a clear visible label; validation and error messages say what is wrong and how to fix it, in plain words.
- [ ] **AC-09** AX-7: every screen stays usable, with no lost content or function, when the display is zoomed to 200 %.
- [ ] **AC-10** The results of this check are recorded per screen in the test records (phase 06).

## Out of scope
Formal WCAG audit, certificate or conformance report ([go-live considerations](../01-business-analysis/go-live-considerations.md), item 8). Offline work (FP-15).

## History
- 2026-12-17 — Criterion IDs F-12.AC-01 to F-12.AC-10 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
