# TC-81 — Logs, secrets and the data of users
Criteria: F-13.AC-01, F-13.AC-08, F-13.AC-09, F-13.AC-10, F-13.AC-11 · Task: T-19 · Kind: Manual (the log of the Docker instance after TC-79 and TC-80, the database, and git)
Languages / devices: not device-dependent

## Steps and expected result
1. Every log line is JSON with a `+03:00` time.
2. The log has sign-in success and failure, limited sign-ins, refused actions, sign-out and system errors.
3. The security events hold the username, and the reason or the method and path. Nothing else about the person.
4. The log does not contain: the passwords used, right or wrong; the database password; a private key; the texts typed in the forms. The database password is not in `docker inspect` either.
5. No page shows the log: no address for it exists in the list of TC-77.
6. The table `users` has only: id, username (as typed and normalized), password hash, role, active state, security stamp, "must change password" and creation time.
7. Passwords are stored as salted hashes.
8. Git, all commits of all branches: no secret file, no private key, no access token of a known form. The passwords in it are test values of the test suite and the placeholder `change-me`.
9. All assets and accounts of the instance come from the synthetic data command.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · 60 log lines, 0 not JSON, 0 with another time; 42 commits · all steps | Pass | — |
