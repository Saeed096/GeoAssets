# D-037 — Sign-out ends the user's sessions on all devices
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-015 (adds to it; its choice stays); F-13.AC-04, F-01; T-07, T-19; BUG-21

## Context
The session is only in the encrypted cookie (D-015). Sign-out deletes the cookie in that browser, but the server keeps no list of sessions. T-19 found that a copy of the cookie still opens pages after sign-out and is renewed by each page (BUG-21). F-13.AC-04 says that a session ends on sign-out.

The server already compares the account's security stamp at every request. A new stamp ends every session of that account.

## Options considered
### Option A — Sign-out gives the account a new security stamp
- Pros:
  - Smallest change: no new table and no migration. It uses the check that already runs at every request.
  - A copy of the cookie stops at the next request.
- Cons:
  - The user is also signed out on their other devices.
### Option B — A table of sessions
- Pros: ends exactly one session; the other devices stay signed in.
- Cons: a new table, a migration, a write at each sign-in, and old rows to clean up.
### Option C — A longest session time, for example 12 hours
- Pros: simple, and it limits every copy.
- Cons: the copy still works after sign-out until that time, so the criterion is not met. It could be added to A.
### Option D — Keep it as it is
- Pros: no work.
- Cons: F-13.AC-04 stays partly unmet.

## Decision
Option A: signing out ends all sessions of the user, on all devices.

## Rationale
- It meets F-13.AC-04 with the least code and no new data about users (F-13.AC-10).
- Signing in again on another device costs little with about 50 users.
- Option B adds a table only to keep the other devices signed in, which no requirement asks for.

## Consequences
- **To change (BUG-21):** `POST /sign-out` in `Shared/Security/SessionEndpoints.cs`, with a test that a copy of the cookie and a second device are both refused afterwards. TC-80 step 6 is run again.
- **The end after 30 minutes without activity is not part of this choice.** `/session-ended` keeps closing only the session of that browser. Otherwise a forgotten tab would sign the user out where they are working.
- **The log** will have a `SessionRevoked` line for each other device at its next request. That is expected.
- **A user who signs out while another device has an unfinished form** loses what was typed there.
- **Revisit if:** users ask to stay signed in on other devices, or external identity (FP-14) is approved.
