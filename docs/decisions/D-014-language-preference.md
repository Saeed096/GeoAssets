# D-014 — Where the language choice is remembered
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-009; F-11, F-01; BR-21, BR-22

## Context
BR-21 sets three rules:
- Arabic is the default on first use.
- The user can switch at any time.
- The choice is remembered **on the device** for the next visit, before and after sign-in (F-11).

Pages are rendered on the server (D-009), so the server must know the language before it writes `lang` and `dir` on `<html>` (BR-22). Switching must not lose the user's place or unsaved form input (F-11).

## Options considered
### Option A — A long-lived cookie (`lang=ar|en`), set by `POST /language`
- Pros:
  - The server reads it on the first request, so the page arrives in the right language and direction with no flash of the wrong direction.
  - It works before sign-in.
  - It belongs to the device, as BR-21 asks.
- Cons:
  - The switch reloads the page. Unsaved form fields must be carried over: the switch submits them, or the page keeps them in session storage and restores them.
### Option B — Browser `localStorage`, read by JavaScript
- Pros: no cookie.
- Cons:
  - The server cannot see it, so the first paint is in the wrong language and direction, then flips.
  - That flip is bad for AX-7 and users, and the page fails without JavaScript.
### Option C — Stored on the user account
- Pros: follows the user across devices.
- Cons:
  - Breaks "remembered on the device" before sign-in.
  - Adds user data that F-13 asks us to keep minimal.

## Decision
Option A. A first-party cookie, `HttpOnly` off, `SameSite=Lax`, `Secure`, valid one year, holds `ar` or `en`. With no cookie, the language is Arabic (BR-21). The language switch posts to `/language` with the current address. Before the post, the page saves unsaved form values in session storage and restores them after the reload.

## Rationale
- **Against B.** Option A is the only option that renders the right direction from the first byte, which matters for RTL. B flips the page after it loads.
- **Against C.** C fails the on-device rule before sign-in.
- **The cost.** The reload is handled by saving and restoring form values.

## Consequences
- **Legal check.** The cookie is functional, not tracking. Whether a consent notice is needed is a go-live question (PDPL, go-live considerations item 5).
- **Test (phase 06).** Switch the language in the middle of the asset form and on the filtered list. Nothing typed and no filter may be lost.
- **Revisit if:** user profiles with preferences are added.
