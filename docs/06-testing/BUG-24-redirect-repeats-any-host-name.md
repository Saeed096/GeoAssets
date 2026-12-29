# BUG-24 — The app accepts any host name, and the HTTPS redirect repeats it
Status: Fixed (2026-12-29)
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

## Fix (2026-12-29, T-21)
The user chose option A of [D-042](../decisions/D-042-names-that-open-the-system.md): with nothing set, only `localhost` and `127.0.0.1` work.
- `deploy/docker-compose.yml`: `AllowedHosts` is `localhost`, `127.0.0.1` and the list in `GEOASSETS_HOST`.
- `deploy/init/generate-secrets.sh`: the same list goes into a new certificate, IP addresses included.
- Test: `TC80_Only_the_names_of_this_system_are_answered` in `HardeningTests`. It reads the value from the compose file. It was committed before the fix (5e94940), to be seen failing there first.

## Verification
2026-12-29:
- The test failed with the compose file of 5e94940 and passes with the fix (2 of 2).
- Step 8 of TC-80 on a clean Ubuntu machine: `localhost`, `127.0.0.1` and the address in `GEOASSETS_HOST` work. `other.example` gets 400 and no redirect.
- TC-95, steps 1 to 6: the same list is in the certificate.
