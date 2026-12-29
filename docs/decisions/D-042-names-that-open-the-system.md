# D-042 — The names and addresses that open the system
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-023, D-031; F-13.AC-05; T-01, T-19, T-21; BUG-24

## Context
- The app answers any host name, and its redirect to HTTPS repeats that name (BUG-24). ASP.NET Core can refuse other names with the setting `AllowedHosts`.
- The user opens the system from a phone by the IP address of the computer. That address differs from one network to another.
- `GEOASSETS_HOST` already gives one name to the certificate (D-023). It cannot hold an IP address correctly, because an address needs another kind of entry in the certificate.
- To decide: what is accepted **when nobody has set a name**.

## Options considered
### Option A — Only this computer, until the addresses are listed
`GEOASSETS_HOST` becomes a list, for example `demo.example;192.168.1.20`. It is used for the accepted names and for a new certificate. `localhost` and `127.0.0.1` always work. With nothing set, only these two work.
- Pros: closes BUG-24 on every copy, also on one whose operator read nothing. One setting for both uses, so the names and the certificate match on a first start.
- Cons: a phone gets a short English "Bad Request" page until the address is in the list. The list must be changed when the network gives the computer a new address. This also applies to the user's own copy at its next update.
### Option B — Every name, until the list is set
- Pros: a phone works at once, also after a change of address.
- Cons: BUG-24 stays open on every copy where the setting was forgotten, and nothing tells the operator.
### Option C — Accept every IP address, and only the listed names
- Pros: a phone works by address with no setting. A wrong *name* is refused.
- Cons: ASP.NET Core has no such setting, so it needs our own code and tests. The redirect can still lead to a foreign IP address.
### Option D — Keep the current state
- Pros: no work.
- Cons: BUG-24 stays open. A normal browser user is not at risk, and the POC has no proxy or cache in front.

## Decision
Option A: with nothing set, the system opens only on the computer it runs on. Other names and addresses are listed in `GEOASSETS_HOST`.

## Rationale
- The safe state is the one that needs no action. What is missing shows itself at once, in the preparation and not in the demo.
- It adds one line of configuration and no application code.
- The certificate needs the addresses in any case, so the operator enters them once.

## Consequences
- `deploy/docker-compose.yml` gets `AllowedHosts`. `deploy/init/generate-secrets.sh` reads the list, and stops the start when an entry is not a name or an IPv4 address.
- An existing certificate is still never overwritten (D-023). After a change of the list, the operator deletes it by hand. The runbook has the steps.
- `appsettings.json` keeps `*`: without Docker the app runs for development only.
- IPv6 addresses are not supported in the list.
- **The user's own copy:** before its next update, `GEOASSETS_HOST` in `deploy/.env` needs the address that the phone uses.
- The change is on the branch of T-21. TC-80 step 8 and TC-95 prove it.
