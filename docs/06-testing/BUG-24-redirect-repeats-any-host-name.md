# BUG-24 — The app accepts any host name, and the HTTPS redirect repeats it
Status: Open
Task: T-01 · Test case: TC-80 (step 8)
Severity: Minor
Found: 2026-12-29, T-19

## Steps to reproduce
1. Send an HTTP request to the instance with another name in the `Host` header.

## Expected / Actual
- **Expected:** 400, because the name is not the one of this system.
- **Actual:** a redirect to HTTPS at the name from the request. `AllowedHosts` is `*` in `appsettings.json`.

**Why it matters:** a normal browser sends the real name, so a user is not at risk directly. A proxy or cache in front of the app could keep a wrong redirect. The POC has neither (architecture §5).

## Proposed fix
Set `AllowedHosts` in `deploy/docker-compose.yml` from `GEOASSETS_HOST`, together with `localhost`. The runbook (T-21) must say that the system opens only with this name. A demo opened by IP address needs the address in the list too.

**Put off to T-21 (2026-12-29):** a phone opens the system by IP address (TC-75 of T-18, T-20), and this fix would refuse that. The runbook decides the final name and addresses.
