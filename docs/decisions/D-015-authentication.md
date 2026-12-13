# D-015 — Authentication and session handling
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-008; F-01, F-02, F-13; BR-1, BR-14..BR-19

## Context
- **Sign-in:** username and password only (F-01). Usernames are case-insensitive and passwords case-sensitive (BR-17).
- **Two roles:** Administrator and Viewer (BR-1).
- **Deactivation and role change** take effect from the user's next protected request (BR-18).
- **Minimum user data:** username, password, role, active state (F-13).
- **Security behaviour:**
  - repeated failed sign-ins are slowed down;
  - idle sessions end;
  - nothing is reachable without sign-in (F-13).
- **Out of scope:** external identity (FP-14) and self-service passwords (FP-21).

## Options considered
### Option A — ASP.NET Core cookie authentication with our own small `users` table and password hasher
- Pros:
  - Exactly the four fields the business asks for.
  - Simple to reason about and to test against BR-14..BR-19.
  - Uses the framework's cookie, antiforgery, password hashing and rate limiting.
- Cons:
  - We write the sign-in, user-management and per-request check code ourselves. It is small.
### Option B — ASP.NET Core Identity (full membership system)
- Pros:
  - Mature, with lockout and a security stamp built in.
- Cons:
  - Its default schema includes email, phone, two-factor, external logins and claims tables. That is more than F-13's minimum data, so it must be trimmed or ignored.
  - Its default pages are not NDS. They would be replaced anyway.
  - BR-15 and BR-16 still need custom code.
### Option C — An external identity server (e.g. Keycloak)
- Pros:
  - Ready for Nafath or Active Directory later.
- Cons:
  - A third container and a second system to configure, which the POC does not need (FP-14 is not approved).

## Decision
Option A:
- **Session:** an encrypted, `HttpOnly`, `Secure`, `SameSite=Strict` cookie.
- **Idle timeout:** the agreed value (design question 3 in [data-model.md](../03-design/data-model.md); recommended 30 minutes, sliding).
- **Password hashing:** the framework's `PasswordHasher` (salted PBKDF2; the hashing parameters are verified in the task).
- **Failed sign-ins:** limited by the built-in rate limiter, per username and per IP.
- **Every protected request** reloads the user's `is_active`, `role` and `security_stamp`. If any changed since sign-in, the session ends or the request is refused (BR-18).

## Rationale
- **Against B.** A meets the business rules with the least data and the least unused machinery. B's benefits (lockout, security stamp) are a few lines in A. Its extra schema conflicts with "minimum user data".
- **Against C.** C is premature until FP-14 is approved.
- **Cost of the per-request check.** One indexed lookup per request is negligible with 50 accounts.

## Consequences
- **Code we own.** We write and test the sign-in, the per-request user check, and the BR-15/BR-16 guards.
- **Logs.** Sign-in success and failure and refused actions are logged with Saudi time and username (F-13).
- **Path to FP-14.** Moving to external identity later swaps the sign-in step only; roles stay in `users`.
- **Revisit if:** FP-14 or FP-21 is approved, or formal ECC compliance asks for features such as MFA (go-live considerations, item 1).
