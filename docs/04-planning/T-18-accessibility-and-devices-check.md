# T-18 — Accessibility and devices check (AX-1..AX-7)
Status: Todo
Features: F-12
Decisions: D-003, D-005, D-009, D-033
Size: M · Week 6 · Depends on: T-07..T-16

## What
- Choose the automated accessibility check tool and record it as a new D-xxx.
- Run AX-1..AX-7 on every screen, in both languages, on a computer and on a phone (portrait and landscape):
  - an automated scan;
  - a keyboard-only run of every function, including the map, dialogs and photo upload;
  - visible focus;
  - 200 % zoom;
  - a contrast check.
- Record the results per screen for phase 06.
- Not tested: the screens with JavaScript off, because it is required (D-033).

## Recommended approach and why
- **Approach: automated scan plus manual keyboard and zoom runs.**
- **Why both:**
  - automated tools find only part of the problems, for example missing labels and contrast;
  - keyboard traps and focus order need a person.
- **Why it suits the business.** The client required the seven practices to be visible in design, implementation **and tests** (round 3, Q-36). A per-screen record is the evidence.
- **Rejected alternative.** A formal WCAG audit. It is out of scope (go-live considerations, item 8).

## Done when
- [ ] Every screen has a recorded result for AX-1..AX-7 in both languages and both device types.
- [ ] Every failure is raised as BUG-xx linked to the task that built the screen.
- [ ] The tool choice is recorded as D-xxx.
