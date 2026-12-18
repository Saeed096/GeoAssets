# D-022 — Structured JSON logs with Saudi time
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: F-13 (AC-01, AC-08, AC-09); T-01, T-07, T-19; D-008 (Saudi time rule); architecture §2 "Logs"

## Context
T-01 must set up structured JSON logs that use Saudi time (F-13). The rules that already apply:
- Logs go to the container output as JSON; security events carry Saudi time and the username where known (architecture §2, F-13.AC-08).
- Logs never contain passwords or form contents (F-13.AC-01, AC-09).
- **D-008:** Saudi time comes from a fixed time-zone conversion, **not from the server clock's zone**.

ASP.NET Core's built-in JSON console formatter writes the time either in UTC or in the server's local zone. It has no option for a named zone. So "Saudi time" needs either our own formatter or a library.

## Options considered
### Option A — Built-in logging (`Microsoft.Extensions.Logging`) with a small custom JSON console formatter
- How: one class of about 60 lines in `Shared/Logging/`. It writes one JSON object per line: `time` (Asia/Riyadh, ISO 8601 with `+03:00`), `level`, `category`, `event`, `message`, and the structured fields of the message.
- Pros: no extra package; uses the supported formatter extension point; every ASP.NET Core and EF Core log goes through it unchanged.
- Cons: our own code to keep correct (covered by a test); no ready-made sinks (files, Seq) — not needed, logs go to the container output.
### Option B — Serilog with `Serilog.AspNetCore` and a compact JSON formatter
- Pros: widely used; many sinks if logs must go elsewhere later; request logging built in.
- Cons: three or four extra packages; its JSON formatters write UTC, so Saudi time still needs a custom enricher or formatter; a second logging model next to the built-in one.
### Option C — Built-in JSON console formatter, container time zone set to `Asia/Riyadh`
- Pros: no code at all.
- Cons: **breaks the D-008 rule** — the time depends on the server's clock zone, so a host without that setting writes the wrong time silently.

## Decision
Option A: the built-in logging with a small custom JSON console formatter that converts every timestamp to Asia/Riyadh.

## Rationale
- Option C is excluded by D-008.
- Between A and B, both need custom code for Saudi time. A adds no dependency and keeps one logging model, which fits the POC size (D-001 C10). B's main strength, many sinks, is not needed: the architecture sends logs to the container output only.

## Rules that follow
- Riyadh has no daylight saving, but the zone comes from `TimeZoneInfo` ("Asia/Riyadh") so the rule stays correct; a fixed `+03:00` is used only if the zone data is missing on the host, and that case is logged once.
- EF Core sensitive-data logging stays off. Connection strings and secrets are never logged. Form contents are never logged (architecture §2).
- The security events themselves (sign-in success and failure, refused actions) are added by T-07 with this formatter.

## Consequences
- A test (TC) checks the format, the `+03:00` time and that a secret does not appear.
- **Revisit if:** logs must be shipped to a central system (then a library with sinks, such as Serilog or OpenTelemetry, may be worth it).
