# T-21 — Demo environment and runbook
Status: In progress
Features: F-13, F-14
Decisions: D-001, D-016, D-017, D-018, D-023, D-029, D-030, D-032, D-033, D-038, D-042
Size: S · Week 7 · Depends on: T-01..T-20

## What
- Prepare the demo machine with `docker compose`, a TLS certificate, the setup values for the first administrator (secret file deleted after first start, D-017), the synthetic data and the basemap.
- Runbook sections: first start, keeping two active administrators, the access-recovery command (D-017), the boundary source with its limits (D-018), and the condition that the browser allows JavaScript (D-033).
- Write a short runbook covering: start, stop, backup and restore (database and photos), reset to fresh synthetic data, and where the logs are.
- Do a dress rehearsal of the client demo.

## Recommended approach and why
- **Approach.** Build the demo from a clean machine, following only the runbook, and fix the runbook wherever it is unclear.
- **Why it suits the business.**
  - The POC is judged in a demo.
  - A rehearsal on a clean machine finds missing steps before the client sees them.
  - The runbook is what another organization's copy would need (A-28).
- **Rejected alternative.** Demo from the developer's laptop. It is easy, but hides setup problems and does not prove the system can be installed.

## Done when
- [ ] A person following only the runbook brings up a working system on a clean Linux machine. (Not run yet: no person is named. Claude did it with the runbook on 2026-12-29, TC-96)
- [x] Backup and restore are tested once. (TC-96, steps 7 and 8)
- [x] The dress rehearsal covers every feature F-01..F-14. (TC-97, by a script in Arabic and English; not yet by the person who presents)
