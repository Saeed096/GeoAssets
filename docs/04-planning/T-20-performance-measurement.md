# T-20 — Performance measurement with 10,000 assets
Status: In progress (2026-12-29): the computer is measured, open are the phone (TC-86) and the last run of TC-87 on mains power · Notes: [T-20 notes](../05-implementation/T-20-performance-measurement.md) · Tests: TC-83 to TC-87 · Bugs: BUG-25 (fixed, to be confirmed by TC-87)
Features: F-14
Decisions: D-010, D-011, D-032, D-039
Size: M · Week 6 · Depends on: T-05, T-06, T-10..T-16

## What
Measure every F-14 target with the synthetic data:
- main pages: 3 s or less;
- search and filters: 2 s or less, for number, name (one word, and several words per BR-24, CHG-03), each filter and the combination.

Measure in Arabic and English, on a computer and a phone. Run the concurrency scenarios in [README](README.md#concurrency-test-scenarios-f-14). Document the environment, device, connection and results.

## Recommended approach and why
- **Approach.** Measure in the browser for page times (what the user feels) and on the server for query times (to find causes). Use the same reference phone and connection as T-05, so the numbers can be compared.
- **Why it suits the business.**
  - Performance is a client success criterion with exact numbers.
  - The client asked that test conditions be documented (Q-32).
  - Measuring early (T-05, T-10) and finally here means no surprise at the demo.
- **Rejected alternative.** A heavy load-testing campaign. The client set no concurrency figure, so a few reasoned scenarios are enough.

## Done when
- [ ] Each target has a recorded result per language and device, with conditions. **Open:** the phone, in both languages (TC-86). The computer is recorded in both languages (TC-83 to TC-85, TC-87).
- [x] Any missed target is raised as BUG-xx with the measured value: BUG-25, for the computer. A miss on the phone would be raised too.
