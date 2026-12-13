# D-017 — First administrator: setup, credentials and access recovery
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Supersedes: D-013
Related: F-01, F-02, F-13; BR-15, BR-20; FP-21; T-07, T-19, T-21

## Context
In round 4 (2026-12-13, [source](../01-business-analysis/sources/answers-round-4-2026-12-13.md)) the client:
- kept "no self-service password change" out of scope (FP-21 stays a future proposal);
- agreed the first-administrator case is a real operational need;
- asked for **a secure technical mechanism to set up the first administrator, manage its credentials and recover access when needed, without adding business functions**.

D-013 covers only the setup. It has no answer for "no administrator can sign in" (forgotten password, departed staff, sign-in throttling). The constraints are:
- BR-15: at least one active administrator must always exist.
- BR-20: setup method is an engineering decision.
- F-01: no public setup or registration page.
- F-13:
  - passwords are hashed and never shown;
  - security events are logged.

## Options considered

### Setup of the first administrator
#### Option S1 — Setup values on first start (D-013), password read from a Docker secret file
- Pros:
  - Automatic with `docker compose up` (F-14 test copies, one copy per organization A-28).
  - The secret file is outside git and outside the container's environment listing.
- Cons:
  - The file must be removed after first start. This goes in the runbook.
#### Option S2 — Same as S1, password in an environment variable (D-013 as written)
- Pros: simplest.
- Cons: environment variables show in `docker inspect` and in process listings.
#### Option S3 — One-time command run by the operator
- Pros: nothing stored in configuration.
- Cons: a manual step on every copy, easy to forget during a demo.

### Recovering access when no administrator can sign in
#### Option R1 — A server command for the operator ("break-glass"), run inside the app container
- Pros:
  - Needs shell access to the server, which is already the highest privilege. It adds **no web page and no new attack surface**.
  - No business function is added: users never see it.
  - Fully logged.
- Cons: needs someone with server access.
#### Option R2 — Reset link by email
- Pros: familiar to users.
- Cons:
  - This is the self-service function (FP-21) that the client left out.
  - It needs an email service.
#### Option R3 — Edit the password hash directly in the database
- Pros: no code.
- Cons:
  - Error-prone and needs knowledge of the hash format.
  - Not logged.
  - Does not sign out old sessions.
#### Option R4 — A built-in master password
- Pros: none worth having.
- Cons: a permanent back door. Unacceptable for a government system.

## Decision
**Setup: S1. Recovery: two levels, with R1 as the last resort.**

1. **Setup (as D-013, made safer).**
   - On first start, if the `users` table has no administrator, the app creates one.
   - The username comes from setup values; the password comes from a Docker secret file.
   - The account is flagged `must_change_password`, so the first sign-in goes straight to a one-time "set a new password" screen.
   - The runbook says to delete the secret file after the first start.
2. **Normal credential management: no change.**
   - Administrators set and reset other users' passwords through user management (F-02).
   - Because BR-15 keeps at least one active administrator, a locked-out administrator is normally reset by another one.
   - The runbook recommends keeping **two** active administrators. This is advice, not a system rule.
3. **Recovery when no administrator can sign in: a server command.**
   - It is run by the operator, for example `docker compose exec app geoassets-admin recover --user <name>`.
   - The command:
     - sets a random one-time password and prints it **once** to the operator's terminal, never to logs;
     - sets `must_change_password`;
     - reactivates the account and clears sign-in throttling for it;
     - changes the security stamp, which signs out every open session of that account (BR-18);
     - writes a security log entry: "access recovered from the server".
   - If the username does not exist, the command creates a new administrator the same way.

## Rationale
- **Meets the client's condition.**
  - Nothing new appears for users. The forced change screen appears only after setup or recovery, as a security step.
  - FP-21 stays out of scope.
- **S1 over S2.** A secret file keeps the setup password out of `docker inspect` and process listings at no extra effort.
- **R1 over R2–R4.**
  - R1 relies on server access, which an attacker on the web does not have.
  - It is logged.
  - It closes old sessions.
  - R2 is the excluded self-service function. R3 is unsafe in practice. R4 is a back door.
- **Two levels.** Most lockouts are solved by another administrator in the normal screens; the server command is only for the rare case where nobody can sign in.

## Consequences
- **Data.** `users` gets a `must_change_password` flag. [data-model.md](../03-design/data-model.md) is updated when this record is accepted.
- **T-07.**
  - Setup from a secret file.
  - The `must_change_password` flow (the `Account/ChangeSetupPassword` slice is renamed `Account/ForcedPasswordChange`).
  - The `recover` command as a small console entry in the same project (D-016).
- **T-19.** Checks that:
  - the command cannot be reached over the web;
  - the one-time password never reaches logs;
  - old sessions end.
- **T-21.** The runbook covers:
  - first start;
  - deleting the secret file;
  - keeping two administrators;
  - the recovery procedure.
- **Revisit if:** FP-21 (self-service) or FP-14 (Nafath or Active Directory) is approved.
