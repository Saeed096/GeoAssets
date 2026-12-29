# T-21 implementation notes — Demo environment, runbook and rehearsal
Task: [T-21](../04-planning/T-21-demo-environment-and-runbook.md) · Features: F-13, F-14 · Decisions: D-016, D-017, D-018, D-023, D-029 to D-033, D-038 and new: [D-042](../decisions/D-042-names-that-open-the-system.md) (proposed)
Date: 2026-12-29 · Tests: TC-95, TC-96, TC-97, and step 8 of TC-80 · State: **stage 1 written, nothing run yet**

T-20 measures the speed on the same computer. So this task has two stages: writing now, and everything that runs after the measuring.

## What was written (stage 1)
| Item | Where |
|---|---|
| Runbook, Arabic and English | [`deploy/runbook-ar.md`](../../deploy/runbook-ar.md), [`deploy/runbook-en.md`](../../deploy/runbook-en.md): next to the files it uses, so another organization's copy has it (A-28) |
| Demo notes | [Arabic](T-21-demo/demo-notes-ar.md), [English](T-21-demo/demo-notes-en.md) |
| Demo script, F-01 to F-14 | [Arabic](T-21-demo/rehearsal-ar.md), [English](T-21-demo/rehearsal-en.md) |
| Fix of BUG-24, with its test | `deploy/docker-compose.yml`, `deploy/init/generate-secrets.sh`, `HardeningTests.cs` |

## Choices in the runbook
- **All commands run in `deploy/`,** so they stay short. Compose finds `.env` and the project name there.
- **Passwords are typed at a prompt** and go to a file. They are not in the command line, the shell history or an environment value (D-017, D-023).
- **The backup has the database, the photos and `.env`.** It leaves out the certificate, the database password and the session keys. A new machine makes its own, a dump does not contain the database password, and the backup holds fewer secrets.
- **The app stops during a backup,** so the database and the photo files match.
- **A phone accepts the certificate warning.** The certificate is not an authority on purpose (BUG-01), and phones normally install only authorities. If the client wants phones without a warning, the certificate must come from their organization (runbook 7.4).
- **The nearby warning (F-07) in the script** uses the prepared pair of T-06 and only changes the category. So nobody has to hit a place within 10 m by hand.

## To check in stage 2
Written from the code and general knowledge, not proved yet:
- memory (4 GB) and disk (10 GB) in section 1;
- every command of the runbook, above all restore (PostGIS extensions in the dump), `tar` in the app image, and the certificate steps 7.3 and 7.4;
- `git clone` of step 2.2: `master` on GitHub does not have this branch yet, so the trial takes the code from the branch and the step itself is proved after the merge;
- that a phone refuses to install the certificate;
- the fix of BUG-24: the test was not run, before or after the fix. The shell script passed only a syntax check (`sh -n`).

## Effect on the user's own copy
After an update with this change, a phone that opens the system by IP address gets "Bad Request", until the address is in `GEOASSETS_HOST` in `deploy/.env` (D-042).

## Still needed from the user
- D-042: which names are accepted when nothing is set.
- The person who tries the runbook, the delivery date, the demo machine, and whether phones are used in the demo.
