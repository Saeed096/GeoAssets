# T-07 — Sign-in, roles, session and first administrator
Status: Done (2026-12-28) · Notes: [T-07 implementation](../05-implementation/T-07-sign-in-and-access-control.md) · Tests: TC-19 to TC-25
Features: F-01, F-13
Decisions: D-013 → D-017, D-015
Size: L · Week 2 · Depends on: T-02, T-03, T-04

## What
- Sign-in and sign-out, built on cookie authentication (D-015).
- Access rules:
  - `Admin` and `SignedIn` policies on every page and endpoint;
  - an anonymous-access allow-list: sign-in, language and static files only.
- A per-request user check (active, role, security stamp) for BR-18.
- Rate limiting on sign-in.
- A 30-minute idle timeout, with the NDS session-timeout warning at 25 minutes.
- The access-denied and session-ended pages.
- Security logging.
- The first administrator from setup values with the password in a Docker secret file, and a forced password change at first sign-in (D-017).
- The server-only `recover` command for when no administrator can sign in (D-017): one-time password shown once, forced change, sessions ended, logged.

## Recommended approach and why
- **Approach: deny by default.** A global rule requires sign-in everywhere. Each anonymous page is opened explicitly, and admin pages add the `Admin` policy.
- **Why it suits the business.**
  - The client asked for good security practice and "no public access" (Q-08, Q-16).
  - With deny-by-default, a forgotten attribute on a new page means "locked", not "open".
- **Tests drive the rules.** Every rule in F-01 and BR-15..BR-18 gets an automated test first, for example: a viewer typing an admin address is refused, and a deactivated user's next request is refused.
- **Rejected alternative.** Securing each page on its own. That is the usual source of accidental exposure.

## Done when
- [ ] All F-01 acceptance criteria pass, including the language and AX criteria. **Open:** AC-08, AC-09, AC-10 and AC-11 need the pages of T-08 to T-16, and AC-18 needs a person with a real phone and real zoom (T-18). The other 13 criteria pass.
- [x] Automated tests cover:
  - username matching regardless of case, and case-sensitive passwords;
  - one general error message;
  - a viewer refused on every admin page and endpoint (on a stand-in page until T-08);
  - a deactivated user or role change taking effect on the next request;
  - rate limiting after repeated failures;
  - the idle timeout.
- [x] Logs show sign-in success and failure and refused actions, with no passwords.
- [x] A clean start creates exactly one administrator, who must change the password at first sign-in.
