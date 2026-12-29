# T-07 implementation notes — Sign-in, roles, session and first administrator
Task: [T-07](../04-planning/T-07-sign-in-and-access-control.md) · Features: F-01, F-13 · Decisions: D-015, D-017, D-014, D-022, D-023 (no new decision)
Date: 2026-12-28 · Tests: TC-19 to TC-25; TC-01 to TC-07, TC-09 and TC-16 updated

## What was built
| Item | Where | Serves |
|---|---|---|
| Sign-in, sign-out, limits on repeated failures | `Features/Account/SignIn*`, `Shared/Security/SignInLimiter.cs` | F-01.AC-02 to AC-05, F-13.AC-03 |
| Deny by default, with the policies `SignedIn`, `Admin` and `PasswordChange` | `Shared/Security/Policies.cs`, `AccessSetup.cs` | F-01.AC-01, F-13.AC-02 |
| User check at every request (active, role, security stamp) | `Shared/Security/SessionEvents.cs` | BR-18, F-01.AC-12 |
| 30-minute session, NDS warning after 25 | `Shared/Security/Session.cs`, `SessionEndpoints.cs`, `wwwroot/js/session-timeout.js` | F-13.AC-04 |
| Access-denied and session-ended pages | `Features/Account/` | F-13.AC-12, AC-13 |
| First administrator and forced password change | `Features/Account/FirstAdministrator.cs`, `ForcedPasswordChange.cshtml` | BR-20, D-017 |
| Server command `recover` | `Features/Account/AccessRecovery.cs` | D-017 |
| Security events | `Shared/Security/SecurityLog.cs` (events 1101–1110) | F-13.AC-08 |
| Volume for the cookie keys, folder for the setup file | `deploy/docker-compose.yml`, `deploy/Dockerfile` | T-01 follow-up, D-017 |
| New prototype for the forced change (approved by the user, 2026-12-29) | `docs/03-design/ui/change-password.html` | F-01, F-11, F-12 |

Removed: the fake user of T-02 (`DevelopmentShellUser.cs`, `DevelopmentShell__Role`).

## How to use it
Run from the repository root.

| What | Command |
|---|---|
| First administrator | Before the first start, put a one-time password (8 to 128 characters) in `deploy/secrets/admin_password`. The folder is git-ignored. Start the containers and sign in as `admin` (`ADMIN_USERNAME` changes the name). Then delete the file |
| No administrator can sign in | `docker compose -f deploy/docker-compose.yml exec app dotnet GeoAssets.Web.dll recover --user <name>` |
| Security events | `docker compose -f deploy/docker-compose.yml logs app`, category `GeoAssets.Security` |
| Development pages | Run in Development and sign in with a real account. Without Docker, use `http://localhost:5080` |

On a Linux server, user id 1654 must be able to read the setup file.

## Choices made inside the decisions (no new D-xxx needed)
- **Open addresses:** sign-in, language, session-ended, the error page and static files. The error page is open because sign-in itself can fail.
- **`/health` now needs sign-in.** It is not on the agreed open list. A monitoring tool would need it open; that is a choice for the user.
- **Development pages** need sign-in in Development. Elsewhere they are 404 for a signed-in user, and a guest is sent to sign-in as for any address. The map files under `/lib/` are open. The points, boundary and basemap need sign-in.
- **Limits:** 5 failures per username and 30 per address in 5 minutes. Only failures count. They are kept in memory (architecture §6), so a restart clears them. Behind Docker Desktop all computers may share one address.
- **Deactivated message only after the right password.** Otherwise it would tell a stranger that the account exists.
- **Password hash:** PBKDF2-HMAC-SHA512 with 220,000 rounds, the OWASP number checked on 2026-12-28. The framework default is 100,000. T-06 uses the same.
- **Every page renews the 30 minutes. Background data does not**, otherwise the basemap and photos would lose their browser cache. Working on a page renews through `/session/keep-alive`.
- **The setup file comes from a folder, not a compose secret.** Compose refuses to start when a secret file is missing, and D-017 asks to delete it.
- **`recover` does not turn a viewer into an administrator**, and refuses to run as the container's main process, because its output would be the container log.
- **Logs:** no IP address, and a typed name that matches no account is not written.

## Deviations from the plan
- The task says the password is in a "Docker secret file". It is a mounted file, for the reason above. D-017's intent is kept: a file, never an environment value.
- "A viewer refused on every admin page" is proved on a stand-in page, because no administrator page exists before T-08.

## Verification (2026-12-28)
- Full test suite: 215 of 215 pass. The rule tests were written first and failed before the code.
- Docker and browser: TC-25.
- The browser check found that sign-in failed over plain HTTP in Development. It is fixed, with a test in TC-19.

## Follow-ups for later tasks (not done here)
- **T-08:** use `UserPasswords` for hashes and rules, and change the security stamp on every role, state or password change. The `Admin` policy goes on each page; TC-20 fails if a policy is missing. The last-administrator rule must also cover synthetic administrators (T-06 notes).
- **T-11:** the points, photo and basemap addresses need `SignedIn`.
- **T-18, T-20:** a phone must use HTTPS and accept the certificate. The plain-HTTP way of the T-05 phone measurements cannot keep a session. The side-menu button covers a little of the text at the page edge on a phone.
- **T-19 (done):** sign-out cleared the cookie in that browser only, and a copy went on. Since BUG-21 sign-out ends every session of the user (D-037).
- **T-19:** when the database is stopped, the error page takes about 47 seconds, because the app retries the connection five times (`EnableRetryOnFailure`, T-04). Since T-07 every signed-in page asks the database, so this now affects every page. Fewer or shorter retries would help.
- **T-21:** the runbook needs the setup file and `recover` steps above.
