# T-19 implementation notes — Security good-practice review
Task: [T-19](../04-planning/T-19-security-review.md) · Features: F-13 · Decisions: D-012, D-015, D-017, D-023, D-034 and new: D-037
Date: 2026-12-29 · Tests: TC-77 to TC-82 · Reviewed: cf2df09

## Result
No way was found to read or change data without the right account. Permissions, antiforgery, uploads, error pages, logs, TLS and secrets pass. Five bugs were found. BUG-20 to BUG-23 are fixed. BUG-24 (Minor) is open and put off to T-21.

## F-13, criterion by criterion
| Criterion | Result | Evidence |
|---|---|---|
| AC-01 passwords | Pass | PBKDF2-SHA512, 220,000 rounds, one place: `Shared/Security/UserPasswords.cs`. No password in the logs: TC-81, TC-24 |
| AC-02 permission on the server | Pass | Deny by default: `Shared/Security/Policies.cs`. The account is read again at each request: `Shared/Security/SessionEvents.cs`. TC-77, TC-78, TC-20 |
| AC-03 repeated failures | Pass | `Shared/Security/SignInLimiter.cs`: 5 per username and 30 per address in 5 minutes. TC-80, TC-19 |
| AC-04 session end | Pass after the fix of BUG-21 | 30 minutes without activity, and sign-out on all devices (D-037): TC-21, TC-80 |
| AC-05 encryption | Pass | TLS 1.2 and 1.3 only, redirect, HSTS: `Program.cs`, TC-80, TC-01. Minor: **BUG-24** |
| AC-06 inputs and photos | Pass, two bugs | Type by content, 5 MB, 50 megapixels, written again: `Features/Assets/AssetFormModel.cs`, `Shared/Photos/PhotoImage.cs`. TC-79, TC-46, TC-63. No raw HTML from data and no SQL built from text in `src/`. Second layer: `Shared/Security/SecurityHeaders.cs` (BUG-20, fixed). Null character: BUG-22, fixed |
| AC-07 error messages | Pass | `Features/Error.cshtml`; all error answers of TC-79; TC-24. BUG-23 is fixed |
| AC-08 logs | Pass | `Shared/Security/SecurityLog.cs`, `Shared/Logging/SaudiJsonConsoleFormatter.cs`. TC-81, TC-24 |
| AC-09 logs hidden, minimum data | Pass | No address shows them; username only, and no name that matches no account. TC-81 |
| AC-10 minimum user data | Pass | Table `users`: `Shared/Data/Entities/User.cs`. TC-81 |
| AC-11 synthetic data | Pass | TC-81, TC-14 |
| AC-12, AC-13 messages | Pass | Both languages, with the next step: TC-20, TC-24 (error page), TC-19 (too many attempts). The full language and accessibility checks are T-17 and T-18 |

Other points of the task: antiforgery on every POST (TC-78); no secrets in git and its history (TC-81); packages and library files (TC-82); security headers (BUG-20).

## What was built
`tests/GeoAssets.Tests/Features/Account/AllEndpointsTests.cs`. It reads the addresses from the running app. Everything outside two short lists (open to all, for viewers) must refuse a viewer, so a new page fails until someone decides who may use it. It was checked by breaking three rules on purpose: it failed each time. The review changed no product code. The user then asked for the fix of BUG-21 on this branch: `Shared/Security/SessionEndpoints.cs`.

## Observed, no bug
- **Keys of the session cookie** are stored unencrypted on the `keys` volume, readable by the app's user only (D-023 treats the other secrets in the same way). Real operation needs a key store.
- **A refused post without the token** is logged by the framework, without the username.
- **A username can be limited by someone else** who types wrong passwords for it. This is the known side of the limit per username (D-015). It ends by itself after 5 minutes.
- **A request over 30 MB** gets 400 without a page. The browser check stops such a photo earlier.

## Follow-ups
- **T-21:** BUG-24 (allowed host names), then step 8 of TC-80 again.
- A new screen that needs an inline script or a file of another site is stopped by the Content Security Policy. Put the script in a file.
- Before real operation: an external penetration test (T-19, rejected for the POC) and a scan of the container images.

## Verification (2026-12-29)
- Full test suite after the fix of BUG-21: 602 of 602 pass (596 before this task). Three parts in parallel, then TC-36 and TC-60 alone.
- `tools/trace-check.cs --strict` and `check-ui.mjs` pass.
- The Docker instance of this review and its data are removed.
