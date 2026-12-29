# TC-96 — The runbook on a clean Linux machine, with backup and restore
Criteria: F-01.AC-07 (partial), F-13.AC-05 (partial), F-14.AC-01 (partial) · Task: T-21 · Kind: Manual
Languages / devices: runbook in AR + EN · Ubuntu 24.04 without Docker

Partial: these criteria have their own test cases. Here they are seen on a machine that was installed with [the runbook](../../deploy/runbook-en.md) only.

## Steps and expected result
Do only what the runbook says. Write down every place where something is missing or unclear, correct it, and start again from clean after a bigger correction.
1. Sections 1 and 2: Docker works, the code and the map file are in place. Record the memory and disk that are used, and correct section 1 with them.
2. Section 3: the system starts, the first administrator signs in and must set a new password. After the password file is deleted, a restart works.
3. Section 4: a second administrator is created.
4. Section 5: `recover` gives a one-time password on the terminal only. It is not in the container log.
5. Section 6: 10,000 assets on the dashboard. The synthetic accounts are deactivated, or can sign in when a password was given.
6. Section 8: stop, start, and a restart of the Docker service. The data and the open session stay.
7. Section 10, backup and restore. Record at each point the counts of assets, users and photo files, and the SHA-256 of one photo:
   - before: with one asset and one photo added by hand;
   - after a loss: an asset deleted from the database, and the photo files deleted;
   - after the restore: the same counts and the same photo as before, seen in the browser too.
8. The same backup on empty volumes (a new machine): the data is back, although the database password is a new one.
9. Section 9: an update with `git pull` and `--build` keeps the data.
10. Section 11: the quick reset brings back a changed and a deleted synthetic asset. The full reset gives an empty system and keeps the certificate.
11. Section 12: every command gives its log. No password is in the log.
12. The Arabic and the English runbook have the same commands.
13. **By a person** who has not seen the system before, with the runbook only: sections 1 to 6.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | d97ce73 · Ubuntu 24.04.5 (WSL), Docker 29.10.2 · steps 1 to 12, by Claude with the commands of the runbook. Exceptions: `git clone` and `git pull` used a file with the branch, because it is not on GitHub yet, and the pulled version changed only documents | Pass | — |
| 2026-12-29 | 2839512 (with the BUG-25 fix of `master`) · same machine · step 9 again, now with changed program code: 10,000 assets, 53 users and 473 photo files are kept, and the new code works | Pass | — |
| 2026-12-29 | Step 13: not run yet. It needs a person, who is not named yet. Checklist: [person-check-ar.md](../05-implementation/T-21-demo/person-check-ar.md) | Not run yet | — |

## Evidence of step 7 and 8 (backup and restore)
| Moment | Active assets | All assets | Users | Photo files | Asset 10003 with its photo, in the browser |
|---|---|---|---|---|---|
| Before the backup | 10,001 | 10,003 | 53 | 476 | photo `1e3bc76331` |
| After the loss | 10,000 | 10,002 | 53 | 0 | — |
| After the restore | 10,001 | 10,003 | 53 | 476 | photo `1e3bc76331` |
| Restore on empty volumes, with a new database password and certificate | 10,001 | 10,003 | 53 | 476 | photo `1e3bc76331` |

`1e3bc76331` is the start of the SHA-256 of the photo. The names and SHA-256 of all 476 photo files were also the same in the backup and after both restores.
