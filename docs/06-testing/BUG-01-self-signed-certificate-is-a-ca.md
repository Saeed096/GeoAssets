# BUG-01 — The generated self-signed certificate is a certificate authority
Status: Fixed
Task: T-01 · Test case: TC-01 (step 7) · Decision: D-023
Severity: Major
Found: 2026-12-18, while importing the certificate into the Windows user trust store so Edge trusts `https://localhost:8443`

## Steps to reproduce
1. `docker compose -f deploy/docker-compose.yml up -d --build` on a new `secrets` volume.
2. `docker cp geoassets-app-1:/run/geoassets-secrets/tls.crt tls.crt`
3. `openssl x509 -in tls.crt -noout -ext basicConstraints` (or open the file in Windows).

## Expected / Actual
- **Expected:** a certificate that can only identify this server: `CA:FALSE`, used for TLS server authentication only.
- **Actual:** `Basic Constraints: Subject Type=CA, Path Length Constraint=None`, and no key-usage limits. This came from the openssl default settings in `deploy/init/generate-secrets.sh`, which add `CA:TRUE` to every `req -x509` certificate.

**Why it matters:** the runbook (T-21, D-023) tells the demo browser to trust this certificate. Trusting a CA certificate means trusting every certificate signed with its key, for any website. The key is kept unencrypted in the `secrets` volume, so anyone who can read that volume could create a certificate for another site that the demo machine would accept.

## Fix
`deploy/init/generate-secrets.sh` now adds `basicConstraints=critical,CA:FALSE`, `keyUsage=critical,digitalSignature,keyEncipherment` and `extendedKeyUsage=serverAuth`. Checked with openssl 3.5.10 from the `alpine:3.22` init image.

The script keeps any certificate that is already in the volume (D-023), so an existing volume keeps the old CA certificate until `tls.crt` and `tls.key` are deleted from it, or the volume is recreated with `down -v`. Anyone who already trusted the old certificate should remove it from their trust store.

## Verification
TC-01 step 7, run 2026-12-18. See the TC-01 results table.
