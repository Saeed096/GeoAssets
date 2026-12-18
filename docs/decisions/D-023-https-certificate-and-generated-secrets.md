# D-023 — HTTPS certificate and generated secrets for the POC
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: F-13 (AC-05); T-01, T-19, T-21; D-016 (no secrets in git), D-017 (secret files); architecture §4 (TLS, Secrets)

## Context
T-01 "Done when": `docker compose up` on a **clean Linux machine** starts both containers and serves an HTTPS page; HTTP redirects to HTTPS; **no secret is in git**.

The architecture already fixes:
- HTTPS in the app (Kestrel) with a certificate from configuration; no reverse proxy (architecture §4, §5).
- The database password comes from a secret file outside git, not an environment variable (architecture §4, D-017).

Open: **where the certificate and the database password come from** on a clean machine. The POC has no public domain name (Q-08: no production hosting now), so a certificate from a public authority is not possible yet.

## Options considered
### Option A — A one-shot `init` container in the compose file generates them on first start
- How: an `init` service (small Alpine image with OpenSSL) runs before the others. If they are missing, it creates a self-signed certificate (valid for `localhost` and a configurable host name) and a random database password as files in a private Docker volume. The `db` container reads the password with `POSTGRES_PASSWORD_FILE`; the app reads the password file and the certificate. Nothing is generated if the files already exist, so a real certificate can be placed there later.
- Pros: **really one command** (`docker compose up`) on a clean machine; no tool on the host but Docker; the secrets never exist in the repository folder, so they cannot be committed by mistake; the password is not in `docker inspect`.
- Cons: the browser warns about the self-signed certificate (expected for a POC; the runbook explains it); the secrets live in a Docker volume, not in a file the operator edits by hand (the operator can still read or replace them through the volume).
### Option B — A setup script on the host generates the files into `deploy/secrets/` (git-ignored), mounted as Docker secrets
- Pros: matches the words "Docker secret files" literally; files are easy to see and replace.
- Cons: two steps (script, then `docker compose up`); needs OpenSSL on the host, or a second script for Windows; a mistake in `.gitignore` could commit the files.
### Option C — The app generates a self-signed certificate in code at first start
- Pros: one command; no extra container.
- Cons: certificate handling mixed into the application code; the database password still needs a source, so it solves only half the problem.
### Option D — ASP.NET Core development certificate (`dotnet dev-certs`)
- Pros: familiar to .NET developers.
- Cons: meant for development only; needs the .NET SDK on the host; does not cover the database password.

## Decision
Option A: a one-shot `init` container generates a self-signed certificate and a random database password into a private Docker volume on first start, and never overwrites existing files.

## Rationale
- Only A meets "`docker compose up` on a clean machine" with no other tool and no manual step (T-01).
- It keeps secrets out of the repository folder entirely, which is stronger than a `.gitignore` rule (D-016).
- It still follows the architecture's intent: the password is read from a file, never from an environment variable (D-017's reason: `docker inspect` and process listings).
- B is the fallback if the client's operators want to manage the files by hand; the app reads file paths from configuration, so switching to B later changes only the compose file.

## Consequences
- **Browser warning:** the demo browser must trust the certificate, or the presenter accepts the warning once. T-21 (demo runbook) covers this, or replaces the file with a certificate from the client's authority.
- **Local development without Docker** uses the same configuration keys with a git-ignored `appsettings.Local.json` (T-01).
- **D-017 (first administrator)** keeps its own host secret file in T-07; this record does not change it.
- **Revisit if:** the POC is hosted under a real domain (then use a certificate from a public or client authority), or the client's operators require Docker secret files on the host (Option B).
