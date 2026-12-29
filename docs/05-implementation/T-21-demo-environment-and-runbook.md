# T-21 implementation notes — Demo environment, runbook and rehearsal
Task: [T-21](../04-planning/T-21-demo-environment-and-runbook.md) · Features: F-13, F-14 · Decisions: D-016, D-017, D-018, D-023, D-029 to D-033, D-038 and new: [D-042](../decisions/D-042-names-that-open-the-system.md)
Date: 2026-12-29 · Tests: TC-95, TC-96, TC-97, and step 8 of TC-80 · State: **tried on a clean machine; the trial by a person is still open**

## What was written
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

## The trial on a clean machine (2026-12-29)
**The machine:** a new Ubuntu 24.04.5 in WSL on the user's computer, named `geoassets-demo`, installed from the official file (SHA-256 checked). Docker came from its official source by step 2.1.

| Part | Result |
|---|---|
| Runbook, sections 2 to 12 | Works, with the corrections below (TC-96) |
| Backup and restore, also on empty volumes | Same counts, same 476 photo files (TC-96) |
| Certificate with several names, new address, own certificate | Works (TC-95) |
| Rehearsal F-01 to F-14, Arabic and English | All 22 steps pass (TC-97) |
| BUG-24 | Fixed (TC-80, step 8) |
| Test suite | 631 of 631 pass, on 2839512 with the BUG-25 fix of `master` |

**Measured:** 7.8 GB of disk with Ubuntu itself (1.3 GB when new). The containers used about 180 MB of memory after the data was loaded. The build took 2.5 minutes after the base images were there. The peak of memory during the build was not measured, so "4 GB" stays an estimate.

**Corrections to the runbook from the trial**
- Step 2.1 went on after a failed download, and Docker was then missing without a clear reason. Now it stops at the first error and says "Docker is installed" only at the end.
- The connection dropped many times. Section 13 now says to run the same command again.
- The size of the map file is shown as `424M`, not 440. `hostname -I` prints the addresses of Docker too.

**Only on the trial machine, not in the runbook:** ports 9080 and 9443, own address ranges for Docker (10.210 and 10.211), and no access to Windows programs. They keep it apart from the other systems of the computer. The runbook does not need them on a machine of its own.

## Not proved
- **A person with only the runbook** (step 13 of TC-96). Checklist in Egyptian Arabic: [person-check-ar.md](T-21-demo/person-check-ar.md).
- `git clone` and `git pull` from GitHub: the branch was not there, so a file with the branch was used.
- Trusting the certificate on Windows (TC-95, step 7), and that a phone refuses to install it.
- A real phone in the rehearsal.
- Slow openings on battery: T-20 saw single openings of 3 to 4.8 s of pages with a map while the laptop was on battery. The cause is likely, not proven. The demo script now says to plug it in.

## Effect on the user's own copy
After an update with this change, a phone that opens the system by IP address gets "Bad Request", until the address is in `GEOASSETS_HOST` in `deploy/.env` (D-042).

## Still needed from the user
- The person who tries the runbook, the delivery date, the demo machine, and whether phones are used in the demo.
